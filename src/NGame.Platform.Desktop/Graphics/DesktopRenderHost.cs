using System.Numerics;
using NGame.Rendering;
using NGame.Rendering.SilkNet;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Graphics;



internal sealed class DesktopRenderHost : IDisposable
{
	private readonly IView _view;
	private readonly SilkNetRenderer _renderer;
	private readonly SceneCamera _sceneCamera;
	private readonly AssetTextureCache _assetTextureCache;
	private readonly RetainingTextureFactory _retainingTextureFactory;
	private readonly IRenderPass[] _renderPasses;
	private bool _disposed;


	public DesktopRenderHost(
		IView view,
		SilkNetRenderer renderer,
		SceneCamera sceneCamera,
		AssetTextureCache assetTextureCache,
		RetainingTextureFactory retainingTextureFactory,
		IEnumerable<IRenderPass> renderPasses
	)
	{
		_view = view;
		_renderer = renderer;
		_sceneCamera = sceneCamera;
		_assetTextureCache = assetTextureCache;
		_retainingTextureFactory = retainingTextureFactory;
		_renderPasses = renderPasses.ToArray();
		_renderer.ContextRestored += OnContextRestored;
	}


	public void Render()
	{
		if (_disposed) return;

		var framebufferSize = _view.FramebufferSize;
		if (framebufferSize.X <= 0 || framebufferSize.Y <= 0) return;

		var viewportSize = new Vector2(framebufferSize.X, framebufferSize.Y);
		_sceneCamera.SetViewportSize(viewportSize);

		if (!_renderer.IsInitialized) _renderer.Initialize();

		var cameraState =
			_sceneCamera.Update()
			?? new CameraRenderState(
				Matrix4x4.Identity,
				Matrix4x4.Identity
			);

		_renderer.Render(
			new RenderTarget(
				0u,
				framebufferSize.X,
				framebufferSize.Y,
				new Vector4(0f, 0f, 0f, 1f)
			),
			new RenderView(cameraState.View, cameraState.ViewProjection),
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
	}


	private void OnContextRestored()
	{
		_assetTextureCache.Restore();
		_retainingTextureFactory.Restore();
	}
}
