using System.Numerics;
using NGame.Rendering;

namespace NGame.Platform.Desktop.Graphics;



internal sealed class DesktopRenderHost : IDisposable
{
	private readonly DesktopGraphicsSession _graphicsSession;
	private readonly SceneCamera _sceneCamera;
	private readonly AssetTextureCache _assetTextureCache;
	private readonly RetainingTextureFactory _retainingTextureFactory;
	private readonly IRenderPass[] _renderPasses;
	private bool _disposed;


	public DesktopRenderHost(
		DesktopGraphicsSession graphicsSession,
		SceneCamera sceneCamera,
		AssetTextureCache assetTextureCache,
		RetainingTextureFactory retainingTextureFactory,
		IEnumerable<IRenderPass> renderPasses
	)
	{
		_graphicsSession = graphicsSession;
		_sceneCamera = sceneCamera;
		_assetTextureCache = assetTextureCache;
		_retainingTextureFactory = retainingTextureFactory;
		_renderPasses = renderPasses.ToArray();
		_graphicsSession.ContextRestored += OnContextRestored;
	}


	public void Render()
	{
		if (_disposed) return;

		var framebufferSize = _graphicsSession.View.FramebufferSize;
		if (framebufferSize.X <= 0 || framebufferSize.Y <= 0) return;

		var viewportSize = new Vector2(framebufferSize.X, framebufferSize.Y);
		_sceneCamera.SetViewportSize(viewportSize);

		var cameraState =
			_sceneCamera.Update()
			?? new CameraRenderState(
				Matrix4x4.Identity,
				Matrix4x4.Identity
			);

		_graphicsSession.Render(
			in cameraState,
			framebufferSize.X,
			framebufferSize.Y,
			_renderPasses
		);
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		_graphicsSession.ContextRestored -= OnContextRestored;
		foreach (var renderPass in _renderPasses)
		{
			if (renderPass is IDisposable disposable) disposable.Dispose();
		}

		_assetTextureCache.Dispose();
		_retainingTextureFactory.Dispose();
	}


	private void OnContextRestored()
	{
		_assetTextureCache.Restore();
		_retainingTextureFactory.Restore();
	}
}
