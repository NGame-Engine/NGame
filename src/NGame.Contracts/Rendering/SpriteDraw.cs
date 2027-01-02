using System.Numerics;

namespace NGame.Rendering;



/// <summary>
/// A single textured sprite quad.
/// </summary>
public readonly struct SpriteDraw
{
	public SpriteDraw() { }


	/// <summary>The texture sampled by the sprite.</summary>
	public ITexture2D Texture { get; init; } = null!;

	/// <summary>The transform applied to the unit quad before projection.</summary>
	public Matrix4x4 Transform { get; init; } = Matrix4x4.Identity;

	/// <summary>The pivot inside the unit quad, where zero is the top-left corner.</summary>
	public Vector2 Pivot { get; init; } = new(0.5f, 0.5f);

	/// <summary>The color multiplied with the texture.</summary>
	public Vector4 Color { get; init; } = Vector4.One;

	/// <summary>
	/// The texture region as normalized x, y, width and height, with the origin
	/// at the top-left of the texture.
	/// </summary>
	public Vector4 TextureRect { get; init; } = new(0f, 0f, 1f, 1f);

	/// <summary>
	/// The paint layer. Lower layers are drawn first, so higher layers cover
	/// lower ones.
	/// </summary>
	public int Layer { get; init; }

	/// <summary>Camera-space depth used to order draws within a layer.</summary>
	public float Depth { get; init; }

	/// <summary>The clipping rectangle applied while drawing, if any.</summary>
	public ScissorRect? Scissor { get; init; }
}
