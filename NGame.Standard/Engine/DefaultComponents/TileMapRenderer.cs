namespace NGame.Engine;



[Component(Discriminator = BuiltInDiscriminators.TileMapRenderer)]
public class TileMapRenderer
{
	public IntVector2 RectangleSize { get; set; }
	public List<Tile> Tiles { get; set; } = [];
}



public struct Tile
{
	public IntVector2 GridPosition { get; set; }
	public Texture? Texture { get; set; }
	public IntVector2 UvPosition { get; set; }
}
