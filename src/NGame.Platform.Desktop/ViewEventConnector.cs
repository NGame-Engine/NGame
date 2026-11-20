using System.Drawing;
using NGame.ApplicationLifecycle;
using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Platform.Desktop.Graphics.Scenes;
using NGame.UpdateLoop;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop;



internal class ViewEventConnector(
	IUpdateTimer updateTimer,
	IView view,
	LowLevelCalls lowLevelCalls,
	DefaultInGameLifeCycle defaultInGameLifeCycle,
	CameraSystem cameraSystem
)
{
	public void ConnectViewEvents()
	{
		view.Resize += vector2D => lowLevelCalls.SetViewPort(
			new Rectangle(Point.Empty, vector2D.ToSize())
		);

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
