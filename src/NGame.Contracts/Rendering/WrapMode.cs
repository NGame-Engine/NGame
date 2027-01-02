namespace NGame.Rendering;



/// <summary>
/// How a texture behaves when sampled outside its bounds.
/// </summary>
public enum WrapMode
{
	/// <summary>Repeats the texture.</summary>
	Repeat,

	/// <summary>Clamps to the texture edge and uses the border color outside.</summary>
	ClampToBorder,

	/// <summary>Clamps to the texture edge.</summary>
	ClampToEdge,

	/// <summary>Repeats the texture with mirrored copies.</summary>
	MirroredRepeat,
}
