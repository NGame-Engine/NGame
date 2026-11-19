using System.Drawing;
using FontStashSharp.Interfaces;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.Gui;



public class Texture2DManager(TextureApi textureApi) : ITexture2DManager
{
	public object CreateTexture(int width, int height)
	{
		uint handle = textureApi.CreateTexture(width, height, null);
		textureApi.SetFilters(handle, SamplerFilter.Linear, SamplerFilter.Linear);
		textureApi.SetWrapMode(handle, WrapMode.ClampToEdge, WrapMode.ClampToEdge);
		return new TextureKey(handle, new Size(width, height));
	}


	public Point GetTextureSize(object texture)
	{
		var glTexture = (TextureKey)texture;
		return new Point(glTexture.Size.Width, glTexture.Size.Height);
	}


	public void SetTextureData(object texture, Rectangle bounds, byte[] data)
	{
		var glTexture = (TextureKey)texture;
		textureApi.UpdateTextureData(glTexture.Handle, bounds, data);
	}
}
