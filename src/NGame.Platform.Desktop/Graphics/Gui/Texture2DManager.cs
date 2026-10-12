using System.Drawing;
using FontStashSharp.Interfaces;
using NGame.Platform.Desktop.Graphics.Common;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Gui;



public class Texture2DManager(GL gl) : ITexture2DManager
{
	public unsafe object CreateTexture(int width, int height)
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
			null
		);

		gl.TexParameter(
			TextureTarget.Texture2D,
			TextureParameterName.TextureMinFilter,
			(int)GLEnum.Linear);
		gl.TexParameter(
			TextureTarget.Texture2D,
			TextureParameterName.TextureMagFilter,
			(int)GLEnum.Linear);
		gl.TexParameter(
			TextureTarget.Texture2D,
			TextureParameterName.TextureWrapS,
			(int)GLEnum.ClampToEdge);
		gl.TexParameter(
			TextureTarget.Texture2D,
			TextureParameterName.TextureWrapT,
			(int)GLEnum.ClampToEdge);

		gl.BindTexture(TextureTarget.Texture2D, 0);

		return new GlTexture { Handle = handle, Width = width, Height = height };
	}


	public Point GetTextureSize(object texture)
	{
		var glTexture = (GlTexture)texture;
		return new Point(glTexture.Width, glTexture.Height);
	}


	public unsafe void SetTextureData(object texture, Rectangle bounds, byte[] data)
	{
		var glTexture = (GlTexture)texture;
		gl.BindTexture(TextureTarget.Texture2D, glTexture.Handle);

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

		gl.BindTexture(TextureTarget.Texture2D, 0);
	}
}
