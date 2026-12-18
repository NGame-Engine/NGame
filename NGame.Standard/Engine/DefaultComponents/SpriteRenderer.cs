using System.Numerics;

namespace NGame.Engine;



[Component(Discriminator = BuiltInDiscriminators.SpriteRenderer)]
public struct SpriteRenderer()
{
	public TextureAtlas? TextureAtlas { get; set; }

	public string SpriteName { get; set; } = "";

	public IntVector4 Color { get; set; } = new(255);

	public Vector2 Offset { get; set; } = new(0.5f, 0.5f);
}
