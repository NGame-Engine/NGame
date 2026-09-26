using System.Drawing;
using System.Numerics;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



[Component(Discriminator = "NGame.Engine.SpriteRenderer")]
public class SpriteRenderer
{
	public bool HasChanged { get; set; }

	public Texture? Texture
	{
		get;
		set => SetValue(out field, value);
	}

	public Rectangle SpriteRectangle
	{
		get;
		set => SetValue(out field, value);
	} = new(0, 0, 16, 16);

	public Color Color
	{
		get;
		set => SetValue(out field, value);
	} = Color.White;

	public Vector2 Offset
	{
		get;
		set => SetValue(out field, value);
	} = new(0.5f, 0.5f);


	private void SetValue<TValue>(out TValue field, TValue value)
	{
		field = value;
		HasChanged = true;
	}
}
