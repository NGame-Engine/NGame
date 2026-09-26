using System.Numerics;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



[Component(Discriminator = "NGame.Engine.TileMapRenderer")]
public class TileMapRenderer
{
	public bool HasChanged { get; set; }

	public Texture? Texture
	{
		get;
		set => SetValue(out field, value);
	}


	private void SetValue<TValue>(out TValue field, TValue value)
	{
		field = value;
		HasChanged = true;
	}
}



public class Tile(int spriteIndex, Vector3 position)
{
	public int SpriteIndex { get; } = spriteIndex;
	public Vector3 Position { get; } = position;
}
