using NGame.ApplicationLifecycle;
using NGame.Platform.Desktop.Graphics.Scenes;
using NGame.UpdateLoop;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop;



internal class ViewEventConnector(
	IUpdateTimer updateTimer,
	IView view,
	GL gl,
	DefaultInGameLifeCycle defaultInGameLifeCycle,
	CameraSystem cameraSystem
)
{
	public void ConnectViewEvents()
	{
		view.Resize += gl.Viewport;
		view.Resize += cameraSystem.SetScreenSize;

		view.Update += _ => updateTimer.RunUpdates();

		view.FocusChanged += isFocusedNow =>
		{
			if (isFocusedNow) defaultInGameLifeCycle.Resume();
			else defaultInGameLifeCycle.Deactivate();
		};

		view.Closing += defaultInGameLifeCycle.Destroy;
	}
}
