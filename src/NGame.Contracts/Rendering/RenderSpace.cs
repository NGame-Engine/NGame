namespace NGame.Rendering;



/// <summary>
/// The coordinate space a renderable is placed in.
/// </summary>
public enum RenderSpace
{
	/// <summary>Screen space, independent of the scene camera.</summary>
	Screen,

	/// <summary>World space, transformed by the scene camera.</summary>
	World,
}
