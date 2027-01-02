using System.Numerics;
using NGame.ApplicationLifecycle;
using NGame.Rendering;
using NGame.UpdateLoop;

namespace NGame.Platform.Web.Rendering;



public sealed class WebRenderHost : IDisposable
{
	private readonly WebGlRenderer _renderer;
	private readonly RetainingTextureFactory _retainingTextureFactory;
	private readonly AssetTextureCache _assetTextureCache;
	private readonly SceneCamera _sceneCamera;
	private readonly IUpdateTimer _updateTimer;
	private readonly DefaultInGameLifeCycle _lifeCycle;
	private readonly IRenderPass[] _renderPasses;
	private bool _started;
	private bool _disposed;


	public WebRenderHost(
		WebGlRenderer renderer,
		RetainingTextureFactory retainingTextureFactory,
		AssetTextureCache assetTextureCache,
		SceneCamera sceneCamera,
		IUpdateTimer updateTimer,
		DefaultInGameLifeCycle lifeCycle,
		IEnumerable<IRenderPass> renderPasses
	)
	{
		_renderer = renderer;
		_retainingTextureFactory = retainingTextureFactory;
		_assetTextureCache = assetTextureCache;
		_sceneCamera = sceneCamera;
		_updateTimer = updateTimer;
		_lifeCycle = lifeCycle;
		_renderPasses = renderPasses.ToArray();
		_renderer.ContextRestored += OnContextRestored;
	}


	public void Start()
	{
		if (_disposed) throw new ObjectDisposedException(nameof(WebRenderHost));
		if (_started) return;

		_started = true;
		_lifeCycle.Resume();
	}


	public void Pause()
	{
		if (_disposed || !_started) return;
		_lifeCycle.Deactivate();
	}


	public void Resume()
	{
		if (_disposed || !_started) return;
		_lifeCycle.Resume();
	}


	public void Render(double timeMs, int width, int height)
	{
		if (_disposed || width <= 0 || height <= 0) return;
		if (!_started) Start();
		if (!_renderer.IsInitialized) _renderer.Initialize();

		_updateTimer.RunUpdates();

		var viewportSize = new Vector2(width, height);
		_sceneCamera.SetViewportSize(viewportSize);
		var cameraState =
			_sceneCamera.Update()
			?? new CameraRenderState(
				Matrix4x4.Identity,
				Matrix4x4.Identity
			);

		_renderer.Render(
			width,
			height,
			new Vector4(0f, 0f, 0f, 1f),
			cameraState.View,
			cameraState.ViewProjection,
			_renderPasses
		);
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		_renderer.ContextRestored -= OnContextRestored;
		foreach (var renderPass in _renderPasses)
		{
			if (renderPass is IDisposable disposable) disposable.Dispose();
		}

		_assetTextureCache.Dispose();
		_retainingTextureFactory.Dispose();
		_renderer.Dispose();
		_lifeCycle.Destroy();
	}


	private void OnContextRestored()
	{
		_assetTextureCache.Restore();
		_retainingTextureFactory.Restore();
	}
}
