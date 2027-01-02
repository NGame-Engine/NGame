using System.Numerics;
using NGame.Rendering.SilkNet.Apis;
using NGame.Rendering.SilkNet.Graphics;
using NGame.Rendering.SilkNet.Pipelines;

namespace NGame.Rendering.SilkNet;



public sealed class SilkNetRenderer : ITextureFactory, IDisposable
{
	private readonly SilkNetRendererOptions _options;
	private readonly RenderList _renderList = new(3);

	private GlApi? _lowLevel;
	private TextureRegistry? _textures;
	private GlobalDataBuffer? _globalDataBuffer;
	private SpritePipeline? _spritePipeline;
	private TileMapPipeline? _tileMapPipeline;
	private TrianglePipeline? _trianglePipeline;
	private IRenderPipeline[] _pipelines = [];
	private bool _isInitialized;
	private bool _wasContextLost;
	private bool _disposed;

	public bool IsInitialized => _isInitialized;
	public int ResourceGeneration => _textures?.Generation ?? 0;
	public GlDialect? Dialect { get; private set; }


	public SilkNetRenderer(SilkNetRendererOptions options)
	{
		_options = options ?? throw new ArgumentNullException(nameof(options));
		if (options.GetProcAddress is null)
		{
			throw new ArgumentException(
				"GetProcAddress is required.",
				nameof(options)
			);
		}
	}


	public event Action? ContextLost;
	public event Action? ContextRestored;


	public void Initialize()
	{
		ThrowIfDisposed();
		if (_isInitialized)
		{
			throw new InvalidOperationException("Renderer is already initialized.");
		}

		var lowLevel = new GlApi(_options.GetProcAddress);
		var dialect = _options.Dialect ?? GlVersionParser.Parse(lowLevel.VersionString);

		_textures ??= new TextureRegistry(lowLevel);
		_textures.Attach(lowLevel);

		var spritePipeline = new SpritePipeline(lowLevel, _textures, dialect);
		var tileMapPipeline = new TileMapPipeline(lowLevel, _textures, dialect);
		var trianglePipeline = new TrianglePipeline(lowLevel, _textures, dialect);
		var globalDataBuffer = new GlobalDataBuffer(lowLevel);

		_lowLevel = lowLevel;
		_spritePipeline = spritePipeline;
		_tileMapPipeline = tileMapPipeline;
		_trianglePipeline = trianglePipeline;
		_globalDataBuffer = globalDataBuffer;
		_pipelines = [spritePipeline, tileMapPipeline, trianglePipeline];
		Dialect = dialect;
		_isInitialized = true;

		if (_wasContextLost)
		{
			_wasContextLost = false;
			ContextRestored?.Invoke();
		}
	}


	public void NotifyContextLost()
	{
		ThrowIfDisposed();
		if (!_isInitialized) return;

		_textures?.Invalidate();
		_lowLevel = null;
		_globalDataBuffer = null;
		_spritePipeline = null;
		_tileMapPipeline = null;
		_trianglePipeline = null;
		_pipelines = [];
		_isInitialized = false;
		_wasContextLost = true;

		ContextLost?.Invoke();
	}


	public void Render(
		in RenderTarget target,
		in RenderView view,
		ReadOnlySpan<IRenderPass> passes
	)
	{
		EnsureInitialized();
		if (target.Width <= 0 || target.Height <= 0) return;

		var lowLevel = _lowLevel!;
		lowLevel.BindFramebuffer(target.Framebuffer);
		lowLevel.SetViewport(target.Width, target.Height);
		lowLevel.SetClearColor(target.ClearColor);
		lowLevel.Clear();
		lowLevel.PrepareFrameState();

		_renderList.BeginFrame();
		foreach (var pipeline in _pipelines) pipeline.BeginFrame();

		var frame = new GlRenderFrame(
			_renderList,
			_spritePipeline!,
			_tileMapPipeline!,
			_trianglePipeline!,
			new Vector2(target.Width, target.Height),
			view.CameraView,
			view.CameraViewProjection
		);

		foreach (var pass in passes)
		{
			pass.Collect(frame);
		}

		_renderList.SortAndGroup();
		_globalDataBuffer!.Update(view.CameraViewProjection);

		for (var i = 0; i < _pipelines.Length; i++)
		{
			_pipelines[i].Prepare(_renderList.GetPipelineItems(i), in view);
		}

		foreach (var run in _renderList.Runs)
		{
			var items = _renderList.Items.Slice(run.Start, run.Count);
			_pipelines[run.PipelineIndex].DrawRun(items);
		}

		lowLevel.SetScissorEnabledStatus(false);
	}


	public ITexture2D CreateTexture(
		int width,
		int height,
		TextureFormat format,
		ReadOnlySpan<byte> pixels,
		SamplerFilter minFilter,
		SamplerFilter magFilter,
		WrapMode wrapModeU,
		WrapMode wrapModeV,
		bool generateMipmaps
	)
	{
		EnsureInitialized();
		var key = _textures!.Create(
			width,
			height,
			format,
			pixels,
			minFilter,
			magFilter,
			wrapModeU,
			wrapModeV,
			generateMipmaps
		);

		return new SilkNetTexture2D(key, format, _textures);
	}


	public void UpdateTexture(
		ITexture2D texture,
		int x,
		int y,
		int width,
		int height,
		ReadOnlySpan<byte> pixels
	)
	{
		EnsureInitialized();
		var glTexture = GetOwnedTexture(texture);

		if (
			x < 0 ||
			y < 0 ||
			width <= 0 ||
			height <= 0 ||
			x + width > texture.Width ||
			y + height > texture.Height
		)
		{
			throw new ArgumentOutOfRangeException(
				nameof(width),
				"Updated region is outside the texture."
			);
		}

		var rgba = TexturePixelConverter.ToRgba(
			pixels,
			texture.Format,
			width * height
		);
		_textures!.Update(
			glTexture.Key,
			x,
			y,
			(uint)width,
			(uint)height,
			rgba
		);
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		if (_isInitialized)
		{
			foreach (var pipeline in _pipelines) pipeline.Destroy();
			_globalDataBuffer?.Destroy();
			_textures?.UnloadAll();
		}

		_isInitialized = false;
		_lowLevel = null;
		_globalDataBuffer = null;
		_spritePipeline = null;
		_tileMapPipeline = null;
		_trianglePipeline = null;
		_pipelines = [];
	}


	private SilkNetTexture2D GetOwnedTexture(ITexture2D texture)
	{
		if (texture is not SilkNetTexture2D glTexture)
		{
			throw new ArgumentException(
				"Texture was not created by this renderer.",
				nameof(texture)
			);
		}

		if (!ReferenceEquals(glTexture.Registry, _textures))
		{
			throw new ArgumentException(
				"Texture belongs to a different renderer.",
				nameof(texture)
			);
		}

		_textures!.ResolveHandle(texture);
		return glTexture;
	}


	private void EnsureInitialized()
	{
		ThrowIfDisposed();
		if (!_isInitialized)
		{
			throw new InvalidOperationException(
				"Renderer is not initialized. Call Initialize with a current GL context."
			);
		}
	}


	private void ThrowIfDisposed()
	{
		if (_disposed) throw new ObjectDisposedException(nameof(SilkNetRenderer));
	}
}
