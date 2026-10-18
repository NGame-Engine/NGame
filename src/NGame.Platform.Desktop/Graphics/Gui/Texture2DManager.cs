using System.Drawing;
using FontStashSharp.Interfaces;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Platform.Desktop.Graphics.Common;

namespace NGame.Platform.Desktop.Graphics.Gui;



public class Texture2DManager(IGraphicsApi graphicsApi) : ITexture2DManager
{
	public object CreateTexture(int width, int height)
	{
		uint handle = graphicsApi.CreateTexture(width, height, null);
		graphicsApi.SetFilters(handle, SamplerFilter.Linear, SamplerFilter.Linear);
		graphicsApi.SetWrapMode(handle, WrapMode.ClampToEdge, WrapMode.ClampToEdge);
		return new GlTexture { Handle = handle, Width = width, Height = height };
	}


	public Point GetTextureSize(object texture)
	{
		var glTexture = (GlTexture)texture;
		return new Point(glTexture.Width, glTexture.Height);
	}


	public void SetTextureData(object texture, Rectangle bounds, byte[] data)
	{
		var glTexture = (GlTexture)texture;
		graphicsApi.UpdateTextureData(glTexture.Handle, bounds, data);
	}
}
