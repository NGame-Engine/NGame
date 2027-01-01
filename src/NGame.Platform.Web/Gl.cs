using System.Runtime.InteropServices;

namespace NGame.Platform.Web;



public static unsafe class Gl
{
	[DllImport("gl")]
	public static extern int gl_init();


	[DllImport("gl")]
	public static extern void gl_clear(float r, float g, float b, float a);


	[DllImport("gl")]
	public static extern uint gl_create_buffer(float* data, int byteSize);


	[DllImport("gl")]
	public static extern void gl_draw_instanced(int count, int instances);
}
