using NGame.ApplicationLifecycle;
using NGame.Platform.Desktop.Graphics.Scenes;
using NGame.UpdateLoop;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Graphics;



internal class ViewEventConnector(
	IUpdateTimer updateTimer,
	IView view,
	GL gl,
	OpenGlRenderer openGlRenderer,
	ThreadThrottler threadThrottler,
	DefaultInGameLifeCycle defaultInGameLifeCycle,
	CameraSystem cameraSystem,
	TextureRegistry textureRegistry
)
{
	public void ConnectViewEvents()
	{
		view.Resize += gl.Viewport;
		view.Resize += cameraSystem.SetScreenSize;

		view.Update += _ => updateTimer.RunUpdates();

		view.Render += _ =>
		{
			openGlRenderer.Render();
			threadThrottler.Throttle(out long _);
		};

		view.FocusChanged += isFocusedNow =>
		{
			if (isFocusedNow) defaultInGameLifeCycle.Resume();
			else defaultInGameLifeCycle.Deactivate();
		};

		view.Closing += defaultInGameLifeCycle.Destroy;
		view.Closing += openGlRenderer.Destroy;
		view.Closing += textureRegistry.UnloadAll;
	}
}
