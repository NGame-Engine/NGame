using System.Drawing;
using FontStashSharp.Interfaces;
using NGame.Engine;
using NGame.Rendering;

namespace NGame.Plugin.MyraUI;



internal sealed class MyraTexture2DManager(ITextureFactory textureFactory)
		: ITexture2DManager, IDisposable
{
	private readonly List<ITexture2D> _textures = [];


	public object CreateTexture(int width, int height)
	{
		var texture = textureFactory.CreateTexture(
				width,
				height,
				TextureFormat.Rgba8,
				ReadOnlySpan<byte>.Empty,
				SamplerFilter.Linear,
				SamplerFilter.Linear,
				WrapMode.ClampToEdge,
				WrapMode.ClampToEdge,
				false
		);
		_textures.Add(texture);
		return texture;
	}


	public Point GetTextureSize(object texture)
	{
		var engineTexture = (ITexture2D)texture;
		return new Point(engineTexture.Width, engineTexture.Height);
	}


	public void SetTextureData(object texture, Rectangle bounds, byte[] data)
	{
		var engineTexture = (ITexture2D)texture;
		textureFactory.UpdateTexture(
				engineTexture,
				bounds.X,
				bounds.Y,
				bounds.Width,
				bounds.Height,
				data
		);
	}


	public void Dispose()
	{
		foreach (var texture in _textures)
		{
			texture.Dispose();
		}

		_textures.Clear();
	}
}
