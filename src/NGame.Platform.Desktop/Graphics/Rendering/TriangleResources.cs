namespace NGame.Platform.Desktop.Graphics.Rendering;



internal static class TriangleResources
{
	public static readonly Resource VertexShader = new(typeof(TriangleResources), "triangle.vert");
	public static readonly Resource FragmentShader = new(typeof(TriangleResources), "triangle.frag");
}
