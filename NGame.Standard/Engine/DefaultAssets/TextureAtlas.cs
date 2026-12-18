namespace NGame.Engine;



[Asset(Discriminator = BuiltInDiscriminators.TextureAtlas)]
public class TextureAtlas : Asset
{
	public Texture? Texture { get; set; }
	public List<Sprite> Sprites { get; set; } = [];
}



public readonly record struct Sprite(string Name, IntVector4 Bounds);
