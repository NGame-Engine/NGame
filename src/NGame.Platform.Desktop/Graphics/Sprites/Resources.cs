namespace NGame.Platform.Desktop.Graphics.Sprites;



internal static class Resources
{
	public static readonly Resource FragmentShader = Create("sprite.frag");
	public static readonly Resource VertexShader = Create("sprite.vert");


	private static Resource Create(string fileName) =>
		new(typeof(Resources), fileName);
}
