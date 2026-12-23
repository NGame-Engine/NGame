namespace NGame.Platform.Desktop.Graphics.Common;



internal static class Resources
{
	public static readonly Resource FragmentShader = Create("quad.frag");
	public static readonly Resource VertexShader = Create("quad.vert");


	private static Resource Create(string fileName) =>
		new(typeof(Resources), fileName);
}
