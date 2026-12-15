using System.Drawing;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



[Asset(Discriminator = "NGame.Engine.TextureAtlas")]
public class TextureAtlas : Asset
{
	public Texture? Texture { get; set; }
	public List<Sprite> Sprites { get; set; } = [];
}



public readonly record struct Sprite(string Name, Rectangle Bounds);
