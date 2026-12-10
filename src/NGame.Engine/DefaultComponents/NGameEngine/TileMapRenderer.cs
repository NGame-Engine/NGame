using System.Drawing;
using System.Numerics;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



[Component(Discriminator = "NGame.Engine.TileMapRenderer")]
public class TileMapRenderer
{
	public Size RectangleSize { get; set; }
	public List<Tile> Tiles { get; set; } = [];
}



public struct Tile
{
	public IntVector2 GridPosition { get; set; }
	public Texture? Texture { get; set; }
	public IntVector2 UvPosition { get; set; }
}



public record struct IntVector2(int X, int Y)
{
	public static Vector2 operator *(IntVector2 vector2, Vector2 other) =>
		new(vector2.X * other.X, vector2.Y * other.Y);


	public static Vector2 operator /(IntVector2 vector2, Vector2 other) =>
		new(vector2.X / other.X, vector2.Y / other.Y);
};
