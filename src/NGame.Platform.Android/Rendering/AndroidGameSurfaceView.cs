using Android.Content;
using Android.Opengl;
using Javax.Microedition.Khronos.Opengles;

namespace NGame.Platform.Android.Rendering;



internal sealed class AndroidGameSurfaceView(
	Context context,
	AndroidRenderHost renderHost
) : GLSurfaceView(context)
{
	public void Initialize()
	{
		SetEGLContextClientVersion(3);
		PreserveEGLContextOnPause = false;
		SetRenderer(new AndroidGlRenderer(renderHost));
	}



	private sealed class AndroidGlRenderer(
		AndroidRenderHost renderHost
	) : Java.Lang.Object, GLSurfaceView.IRenderer
	{
		public void OnSurfaceCreated(
			IGL10? gl,
			Javax.Microedition.Khronos.Egl.EGLConfig? config
		) =>
			renderHost.OnSurfaceCreated();


		public void OnSurfaceChanged(IGL10? gl, int width, int height) =>
			renderHost.OnSurfaceChanged(width, height);


		public void OnDrawFrame(IGL10? gl) =>
			renderHost.OnDrawFrame();
	}
}
