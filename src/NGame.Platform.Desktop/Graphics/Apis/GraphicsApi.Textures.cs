using System.Drawing;
using NGame.Engine;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



public partial class GraphicsApi
{
	public uint CreateTexture(int width, int height, ReadOnlySpan<byte> data)
	{
		uint handle = gl.GenTexture();
		gl.BindTexture(TextureTarget.Texture2D, handle);

		gl.TexImage2D(
			TextureTarget.Texture2D,
			0,
			InternalFormat.Rgba8,
			(uint)width,
			(uint)height,
			0,
			PixelFormat.Rgba,
			PixelType.UnsignedByte,
			data
		);

		return handle;
	}


	public unsafe void UpdateTextureData(uint handle, Rectangle bounds, byte[] data)
	{
		gl.BindTexture(TextureTarget.Texture2D, handle);

		fixed (byte* ptr = data)
		{
			gl.TexSubImage2D(
				TextureTarget.Texture2D,
				0,
				bounds.X,
				bounds.Y,
				(uint)bounds.Width,
				(uint)bounds.Height,
				PixelFormat.Rgba,
				PixelType.UnsignedByte,
				ptr
			);
		}
	}


	public void BindTexture(uint textureId)
	{
		gl.ActiveTexture(TextureUnit.Texture0);
		gl.BindTexture(TextureTarget.Texture2D, textureId);
	}


	public void SetFilters(uint textureId, SamplerFilter min, SamplerFilter max)
	{
		gl.TextureParameter(
			textureId,
			TextureParameterName.TextureMinFilter,
			(int)min.ToSilkNet()
		);

		gl.TextureParameter(
			textureId,
			TextureParameterName.TextureMagFilter,
			(int)max.ToSilkNet()
		);
	}


	public void SetWrapMode(uint textureId, WrapMode modeS, WrapMode modeT)
	{
		gl.TextureParameter(
			textureId,
			TextureParameterName.TextureWrapS,
			(int)modeS.ToSilkNet()
		);

		gl.TextureParameter(
			textureId,
			TextureParameterName.TextureWrapT,
			(int)modeT.ToSilkNet()
		);
	}


	public void GenerateMipmap() => gl.GenerateMipmap(TextureTarget.Texture2D);


	public void DeleteTexture(uint textureId) => gl.DeleteTexture(textureId);
}
