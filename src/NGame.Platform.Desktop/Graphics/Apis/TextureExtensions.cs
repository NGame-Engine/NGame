using NGame.Rendering;
using Silk.NET.OpenGL;
using TextureWrapMode = Silk.NET.OpenGL.TextureWrapMode;

namespace NGame.Platform.Desktop.Graphics.Apis;



internal static class TextureExtensions
{
	extension(WrapMode wrapMode)
	{
		public TextureWrapMode ToSilkNet() =>
			wrapMode switch
			{
				WrapMode.Repeat => TextureWrapMode.Repeat,
				WrapMode.ClampToBorder => TextureWrapMode.ClampToBorder,
				WrapMode.ClampToEdge => TextureWrapMode.ClampToEdge,
				WrapMode.MirroredRepeat => TextureWrapMode.MirroredRepeat,
				_ => throw new ArgumentOutOfRangeException(),
			};
	}



	extension(SamplerFilter samplerFilter)
	{
		public TextureMinFilter ToSilkNetMin() =>
			samplerFilter switch
			{
				SamplerFilter.Nearest => TextureMinFilter.Nearest,
				SamplerFilter.Linear => TextureMinFilter.Linear,
				_ => throw new ArgumentOutOfRangeException(),
			};


		public TextureMagFilter ToSilkNetMag() =>
			samplerFilter switch
			{
				SamplerFilter.Nearest => TextureMagFilter.Nearest,
				SamplerFilter.Linear => TextureMagFilter.Linear,
				_ => throw new ArgumentOutOfRangeException(),
			};
	}
}
