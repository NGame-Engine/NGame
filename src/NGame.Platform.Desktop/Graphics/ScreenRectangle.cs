namespace NGame.Platform.Desktop.Graphics;



internal struct ScreenRectangle
{
	public float Bottom;
	public float Left;
	public float Top;
	public float Right;


	public void GrowToInclude(float x, float y)
	{
		Bottom = float.Min(Bottom, y);
		Left = float.Min(Left, x);
		Top = float.Max(Top, y);
		Right = float.Max(Right, x);
	}


	public readonly bool Overlaps(ScreenRectangle other) =>
		other.Left < Right &&
		other.Right > Left &&
		other.Bottom < Top &&
		other.Top > Bottom;
}
