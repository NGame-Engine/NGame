using System.Numerics;
using NGame.ApplicationLifecycle;
using NGame.Platform.Desktop.Graphics;
using NGame.Rendering;
using NGame.UpdateLoop;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop;



internal class ViewEventConnector(
	IUpdateTimer updateTimer,
	IView view,
	DefaultInGameLifeCycle defaultInGameLifeCycle,
	SceneCamera sceneCamera,
	DesktopRenderHost renderHost
)
{
	public void ConnectViewEvents()
	{
		sceneCamera.SetViewportSize(
			new Vector2(view.FramebufferSize.X, view.FramebufferSize.Y)
		);
		view.FramebufferResize += size =>
			sceneCamera.SetViewportSize(new Vector2(size.X, size.Y));
		view.Update += _ => updateTimer.RunUpdates();
		view.Render += _ => renderHost.Render();

		view.FocusChanged += isFocusedNow =>
		{
			if (isFocusedNow) defaultInGameLifeCycle.Resume();
			else defaultInGameLifeCycle.Deactivate();
		};

		view.Closing += () =>
		{
			renderHost.Dispose();
			defaultInGameLifeCycle.Destroy();
		};
	}
}
