using System.Numerics;
using NGame.Rendering;

namespace NGame.Platform.Web.Rendering;



public sealed class WebGlRenderer : ITextureFactory, IDisposable
{
	private readonly WebGlRendererOptions _options;
	private readonly WebRenderList _renderList = new(3);
	private readonly WebGlTextureRegistry _textures = new();

	private WebGlSpritePipeline? _spritePipeline;
	private WebGlTileMapPipeline? _tileMapPipeline;
	private WebGlTrianglePipeline? _trianglePipeline;
	private bool _isInitialized;
	private bool _nativeInitialized;
	private bool _wasContextLost;
	private bool _disposed;

	public bool IsInitialized => _isInitialized;
	public int ResourceGeneration => _textures.Generation;


	public WebGlRenderer(WebGlRendererOptions options)
	{
		_options = options ?? throw new ArgumentNullException(nameof(options));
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

		if (_nativeInitialized)
		{
			WebGlNative.ng_webgl_shutdown();
			_nativeInitialized = false;
		}

		if (WebGlNative.ng_webgl_init(_options.CanvasSelector) == 0)
		{
			throw new InvalidOperationException(
				"Unable to create a WebGL2 context for the canvas."
			);
		}

		_nativeInitialized = true;
		_spritePipeline = new WebGlSpritePipeline(_textures);
		_tileMapPipeline = new WebGlTileMapPipeline(_textures);
		_trianglePipeline = new WebGlTrianglePipeline(_textures);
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

		_textures.Invalidate();
		_spritePipeline = null;
		_tileMapPipeline = null;
		_trianglePipeline = null;
		_isInitialized = false;
		_wasContextLost = true;

		ContextLost?.Invoke();
	}


	public unsafe void Render(
		int width,
		int height,
		Vector4 clearColor,
		Matrix4x4 cameraView,
		Matrix4x4 cameraViewProjection,
		ReadOnlySpan<IRenderPass> passes
	)
	{
		EnsureInitialized();
		if (width <= 0 || height <= 0) return;

		var cameraMatrix = cameraViewProjection;
		WebGlNative.ng_webgl_begin_frame(
			width,
			height,
			&cameraMatrix.M11,
			clearColor.X,
			clearColor.Y,
			clearColor.Z,
			clearColor.W
		);

		_renderList.BeginFrame();
		_spritePipeline!.BeginFrame();
		_tileMapPipeline!.BeginFrame();
		_trianglePipeline!.BeginFrame();

		var viewportSize = new Vector2(width, height);
		var frame = new WebGlRenderFrame(
			_renderList,
			_spritePipeline,
			_tileMapPipeline,
			_trianglePipeline,
			viewportSize,
			cameraView,
			cameraViewProjection
		);

		foreach (var pass in passes)
		{
			pass.Collect(frame);
		}

		_renderList.SortAndGroup();
		_spritePipeline.Prepare(
			_renderList.GetPipelineItems(0),
			viewportSize,
			cameraViewProjection
		);
		_tileMapPipeline.Prepare(
			_renderList.GetPipelineItems(1),
			viewportSize,
			cameraViewProjection
		);
		_trianglePipeline.Prepare(
			_renderList.GetPipelineItems(2),
			viewportSize,
			cameraViewProjection
		);

		foreach (var run in _renderList.Runs)
		{
			var items = _renderList.Items.Slice(run.Start, run.Count);
			switch (run.PipelineIndex)
			{
				case 0:
					_spritePipeline.DrawRun(items);
					break;
				case 1:
					_tileMapPipeline.DrawRun(items);
					break;
				case 2:
					_trianglePipeline.DrawRun(items);
					break;
			}
		}

		WebGlNative.ng_webgl_end_frame();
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
		var key = _textures.Create(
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

		return new WebGlTexture2D(key, format, _textures);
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

		var rgba = WebTexturePixelConverter.ToRgba(
			pixels,
			texture.Format,
			width * height
		);
		_textures.Update(
			glTexture.Key,
			x,
			y,
			width,
			height,
			rgba
		);
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		if (_isInitialized)
		{
			_textures.UnloadAll();
		}

		if (_nativeInitialized)
		{
			WebGlNative.ng_webgl_shutdown();
			_nativeInitialized = false;
		}

		_isInitialized = false;
		_spritePipeline = null;
		_tileMapPipeline = null;
		_trianglePipeline = null;
	}


	private WebGlTexture2D GetOwnedTexture(ITexture2D texture)
	{
		if (texture is not WebGlTexture2D glTexture)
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

		_textures.ResolveHandle(texture);
		return glTexture;
	}


	private void EnsureInitialized()
	{
		ThrowIfDisposed();
		if (!_isInitialized)
		{
			throw new InvalidOperationException(
				"Renderer is not initialized. Call Initialize with a current WebGL context."
			);
		}
	}


	private void ThrowIfDisposed()
	{
		if (_disposed) throw new ObjectDisposedException(nameof(WebGlRenderer));
	}
}



internal interface IRenderPipeline
{
	void BeginFrame();

	void Prepare(
		ReadOnlySpan<WebRenderItem> items,
		Vector2 viewportSize,
		Matrix4x4 cameraViewProjection
	);

	void DrawRun(ReadOnlySpan<WebRenderItem> items);
}
