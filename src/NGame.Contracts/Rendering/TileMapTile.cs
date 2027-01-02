using System.Numerics;

namespace NGame.Rendering;



/// <summary>
/// One tile of a tilemap draw command.
/// </summary>
public readonly struct TileMapTile
{
	/// <summary>The grid position of the tile in tile units.</summary>
	public Vector2 GridPosition { get; init; }

	/// <summary>The top-left texture coordinate of the tile in pixels.</summary>
	public Vector2 UvPosition { get; init; }
}
