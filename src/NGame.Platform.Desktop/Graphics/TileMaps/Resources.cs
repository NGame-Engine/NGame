namespace NGame.Platform.Desktop.Graphics.TileMaps;



internal static class Resources
{
	public static readonly Resource FragmentShader = Create("tilemap.frag");
	public static readonly Resource VertexShader = Create("tilemap.vert");


	private static Resource Create(string fileName) =>
		new(typeof(Resources), fileName);
}
