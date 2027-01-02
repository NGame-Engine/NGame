using System.Numerics;

namespace NGame.Rendering;



/// <summary>
/// A rectangular tilemap drawn from one texture.
/// </summary>
public readonly struct TileMapDraw
{
	public TileMapDraw() { }


	/// <summary>The texture sampled by the tilemap.</summary>
	public ITexture2D Texture { get; init; } = null!;

	/// <summary>The tiles to draw.</summary>
	public ReadOnlyMemory<TileMapTile> Tiles { get; init; }

	/// <summary>The transform applied to the tilemap before projection.</summary>
	public Matrix4x4 Transform { get; init; } = Matrix4x4.Identity;

	/// <summary>The size of one tile in texture pixels.</summary>
	public Vector2 RectangleSize { get; init; }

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
