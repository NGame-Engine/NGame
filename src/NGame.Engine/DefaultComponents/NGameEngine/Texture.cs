using System.Drawing;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



[Asset(Discriminator = "NGame.Engine.Texture")]
public class Texture : Asset
{
	public Size Size { get; set; } = new(100, 100);
	public TextureWrapMode WrapModeU { get; set; } = TextureWrapMode.Repeat;
	public TextureWrapMode WrapModeV { get; set; } = TextureWrapMode.Repeat;
	public SamplerFilter MinFilter { get; set; } = SamplerFilter.Linear;
	public SamplerFilter MagFilter { get; set; } = SamplerFilter.Linear;
	public MipmapMode MipmapMode { get; set; } = MipmapMode.Linear;

	public bool GenerateMipMap { get; set; }
	public int MipmapMinLevel { get; set; }
	public int MipmapMaxLevel { get; set; } = 8;
}



public enum TextureWrapMode
{
	Repeat,
	ClampToBorder,
	ClampToEdge,
	MirroredRepeat
}



public enum SamplerFilter
{
	Nearest,
	Linear
}



public enum MipmapMode
{
	Nearest,
	Linear
}
