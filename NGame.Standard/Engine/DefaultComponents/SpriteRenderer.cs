using System.Drawing;
using System.Numerics;

namespace NGame.Engine;



[Component(Discriminator = "NGame.Engine.SpriteRenderer")]
public struct SpriteRenderer()
{
	public TextureAtlas? TextureAtlas { get; set; }

	public string SpriteName { get; set; } = "";

	public Color Color { get; set; } = Color.White;

	public Vector2 Offset { get; set; } = new(0.5f, 0.5f);
}
