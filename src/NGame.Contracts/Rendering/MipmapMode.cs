namespace NGame.Rendering;



/// <summary>
/// How mipmap levels are filtered when sampled.
/// </summary>
public enum MipmapMode
{
	/// <summary>Uses the nearest mipmap level.</summary>
	Nearest,

	/// <summary>Interpolates between neighboring mipmap levels.</summary>
	Linear,
}
