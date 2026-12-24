using System.Numerics;

namespace NGame.Engine;



[Component(Discriminator = BuiltInDiscriminators.SpriteRenderer)]
public struct SpriteRenderer()
{
	public TextureAtlas? TextureAtlas { get; set; }

	public string SpriteName { get; set; } = "";

	public Color32 Color { get; set; } = Color32.White;

	public Vector2 Pivot { get; set; } = new(0.5f, 0.5f);
}
