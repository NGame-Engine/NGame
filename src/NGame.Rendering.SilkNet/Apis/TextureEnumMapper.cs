using Silk.NET.OpenGL;

namespace NGame.Rendering.SilkNet.Apis;



internal static class TextureEnumMapper
{
	public static TextureMinFilter ToSilkNetMin(this SamplerFilter filter) =>
		filter switch
		{
			SamplerFilter.Nearest => TextureMinFilter.Nearest,
			SamplerFilter.Linear => TextureMinFilter.Linear,
			_ => throw new ArgumentOutOfRangeException(nameof(filter)),
		};


	public static TextureMagFilter ToSilkNetMag(this SamplerFilter filter) =>
		filter switch
		{
			SamplerFilter.Nearest => TextureMagFilter.Nearest,
			SamplerFilter.Linear => TextureMagFilter.Linear,
			_ => throw new ArgumentOutOfRangeException(nameof(filter)),
		};


	public static TextureWrapMode ToSilkNet(this WrapMode wrapMode) =>
		wrapMode switch
		{
			WrapMode.Repeat => TextureWrapMode.Repeat,
			WrapMode.ClampToBorder => TextureWrapMode.ClampToBorder,
			WrapMode.ClampToEdge => TextureWrapMode.ClampToEdge,
			WrapMode.MirroredRepeat => TextureWrapMode.MirroredRepeat,
			_ => throw new ArgumentOutOfRangeException(nameof(wrapMode)),
		};
}
