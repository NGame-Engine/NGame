using NGame.Engine;
using Silk.NET.OpenGL;
using TextureWrapMode = Silk.NET.OpenGL.TextureWrapMode;

namespace NGame.Platform.Desktop.Graphics.Apis;



public static class TextureExtensions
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
				_ => throw new ArgumentOutOfRangeException()
			};
	}



	extension(SamplerFilter samplerFilter)
	{
		public TextureMagFilter ToSilkNet() =>
			samplerFilter switch
			{
				SamplerFilter.Nearest => TextureMagFilter.Nearest,
				SamplerFilter.Linear => TextureMagFilter.Linear,
				_ => throw new ArgumentOutOfRangeException()
			};
	}
}
