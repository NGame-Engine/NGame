using System.Drawing;

namespace NGame.Engine;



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
