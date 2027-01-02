using System.Numerics;
using Android.App;
using Android.Opengl;
using NGame.ApplicationLifecycle;
using NGame.Rendering;
using NGame.Rendering.SilkNet;
using NGame.UpdateLoop;

namespace NGame.Platform.Android.Rendering;



internal sealed class AndroidRenderHost : IDisposable
{
	private readonly SilkNetRenderer _renderer;
	private readonly AndroidTextureFactorySwitcher _textureFactorySwitcher;
	private readonly RetainingTextureFactory _retainingTextureFactory;
	private readonly AssetTextureCache _assetTextureCache;
	private readonly SceneCamera _sceneCamera;
	private readonly IUpdateTimer _updateTimer;
	private readonly DefaultInGameLifeCycle _lifeCycle;
	private readonly IRenderPass[] _renderPasses;

	private AndroidGameSurfaceView? _surfaceView;
	private Vector2 _viewportSize = Vector2.One;
	private bool _paused;
	private bool _disposed;


	public AndroidRenderHost(
		SilkNetRenderer renderer,
		AndroidTextureFactorySwitcher textureFactorySwitcher,
		RetainingTextureFactory retainingTextureFactory,
		AssetTextureCache assetTextureCache,
		SceneCamera sceneCamera,
		IUpdateTimer updateTimer,
		DefaultInGameLifeCycle lifeCycle,
		IEnumerable<IRenderPass> renderPasses
	)
	{
		_renderer = renderer;
		_textureFactorySwitcher = textureFactorySwitcher;
		_retainingTextureFactory = retainingTextureFactory;
		_assetTextureCache = assetTextureCache;
		_sceneCamera = sceneCamera;
		_updateTimer = updateTimer;
		_lifeCycle = lifeCycle;
		_renderPasses = renderPasses.ToArray();
	}


	public void Attach(Activity activity)
	{
		if (_disposed) throw new ObjectDisposedException(nameof(AndroidRenderHost));
		if (_surfaceView != null)
		{
			throw new InvalidOperationException("Render host is already attached.");
		}

		var surfaceView = new AndroidGameSurfaceView(activity, this);
		surfaceView.Initialize();
		_surfaceView = surfaceView;
		activity.SetContentView(surfaceView);
	}


	public void Pause()
	{
		if (_disposed || _paused) return;

		_paused = true;
		_surfaceView?.OnPause();
		NotifyContextLost();
		_lifeCycle.Stop();
	}


	public void Resume()
	{
		if (_disposed || !_paused) return;

		_paused = false;
		_surfaceView?.OnResume();
		_lifeCycle.Resume();
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		if (!_paused)
		{
			_paused = true;
			_surfaceView?.OnPause();
		}

		NotifyContextLost();

		foreach (var renderPass in _renderPasses)
		{
			if (renderPass is IDisposable disposable) disposable.Dispose();
		}

		_assetTextureCache.Dispose();
		_retainingTextureFactory.Dispose();
		_renderer.Dispose();
		_lifeCycle.Destroy();
		_surfaceView = null;
	}


	internal void OnSurfaceCreated()
	{
		if (_disposed) return;

		if (_renderer.IsInitialized) _renderer.NotifyContextLost();

		_textureFactorySwitcher.Attach(_renderer);
		_renderer.Initialize();
		_assetTextureCache.Restore();
		_retainingTextureFactory.Restore();
	}


	internal void OnSurfaceChanged(int width, int height)
	{
		if (width <= 0 || height <= 0) return;

		_viewportSize = new Vector2(width, height);
		_sceneCamera.SetViewportSize(_viewportSize);
	}


	internal void OnDrawFrame()
	{
		if (_disposed || !_renderer.IsInitialized) return;
		if (_viewportSize.X <= 0f || _viewportSize.Y <= 0f) return;

		_updateTimer.RunUpdates();
		_sceneCamera.SetViewportSize(_viewportSize);

		var cameraState =
			_sceneCamera.Update()
			?? new CameraRenderState(
				Matrix4x4.Identity,
				Matrix4x4.Identity
			);

		_renderer.Render(
			new RenderTarget(
				0u,
				(int)_viewportSize.X,
				(int)_viewportSize.Y,
				new Vector4(0f, 0f, 0f, 1f)
			),
			new RenderView(cameraState.View, cameraState.ViewProjection),
			_renderPasses
		);
	}


	private void NotifyContextLost()
	{
		if (_renderer.IsInitialized) _renderer.NotifyContextLost();
		_textureFactorySwitcher.Detach();
	}
}
