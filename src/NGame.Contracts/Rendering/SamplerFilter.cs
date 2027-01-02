namespace NGame.Rendering;



/// <summary>
/// How a texture is filtered when sampled.
/// </summary>
public enum SamplerFilter
{
	/// <summary>Uses the nearest texel.</summary>
	Nearest,

	/// <summary>Interpolates between neighboring texels.</summary>
	Linear,
}
