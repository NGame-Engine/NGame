using Silk.NET.Maths;

namespace NGame.Platform.Desktop.Graphics;



public class WindowSettings
{
	public const string JsonKey = "NGame.Platform.Desktop:Window";

	public string Title { get; set; } = "NGame Desktop";
	public int StartWidth { get; set; } = 400;
	public int StartHeight { get; set; } = 300;

	public Vector2D<int> StartSize => new(StartWidth, StartHeight);
}
