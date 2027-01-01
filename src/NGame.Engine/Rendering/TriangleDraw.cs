using System.Numerics;

namespace NGame.Rendering;



/// <summary>
/// A submitted batch of colored, optionally textured triangles.
/// </summary>
public readonly struct TriangleDraw
{
	public TriangleDraw() { }


	/// <summary>The texture sampled by every vertex, or null for untextured geometry.</summary>
	public ITexture2D? Texture { get; init; }

	/// <summary>The triangle vertices.</summary>
	public ReadOnlyMemory<RenderVertex> Vertices { get; init; }

	/// <summary>
	/// Triangle indices. When empty, vertices are consumed as consecutive
	/// triangles.
	/// </summary>
	public ReadOnlyMemory<uint> Indices { get; init; }

	/// <summary>The coordinate space of the vertices before <see cref="Transform"/>.</summary>
	public RenderSpace Space { get; init; } = RenderSpace.Screen;

	/// <summary>
	/// The paint layer. Lower layers are drawn first, so higher layers cover
	/// lower ones.
	/// </summary>
	public int Layer { get; init; }

	/// <summary>Camera-space depth used to order draws within a layer.</summary>
	public float Depth { get; init; }

	/// <summary>A transform applied to the vertices before projection.</summary>
	public Matrix4x4 Transform { get; init; } = Matrix4x4.Identity;

	/// <summary>The clipping rectangle applied while drawing, if any.</summary>
	public ScissorRect? Scissor { get; init; }
}
