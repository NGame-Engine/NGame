using System.Drawing;
using Microsoft.Extensions.Logging;
using NGame.Assets;
using NGame.Platform.Desktop.Graphics.Apis;
using StbImageSharp;
using Texture = NGame.Engine.Texture;

namespace NGame.Platform.Desktop.Graphics;



internal record TextureKey(uint TextureId, Size Size);



internal class TextureRegistry(
	ILogger<TextureRegistry> logger,
	IGraphicsApi graphicsApi,
	IAssetProvider assetProvider
)
{
	private readonly Dictionary<Texture, TextureKey> _keys = [];


	public TextureKey Get(Texture texture)
	{
		if (_keys.TryGetValue(texture, out var key))
		{
			return key;
		}

		logger.LogDebug("Texture {Id} is loaded on demand", texture.Id);
		return LoadTexture(texture);
	}


	private TextureKey LoadTexture(Texture texture)
	{
		var imageFileData = assetProvider.GetData(texture.Id);
		var imageResult =
			ImageResult.FromMemory(imageFileData, ColorComponents.RedGreenBlueAlpha);

		var textureId =
			graphicsApi.CreateTexture(
				imageResult.Width, imageResult.Height, imageResult.Data);

		graphicsApi.SetWrapMode(textureId, texture.WrapModeU, texture.WrapModeV);
		graphicsApi.SetFilters(textureId, texture.MinFilter, texture.MagFilter);

		graphicsApi.BindTexture(textureId);
		graphicsApi.GenerateMipmap();


		var size = new Size(imageResult.Width, imageResult.Height);

		var samplerKey = new TextureKey(textureId, size);
		_keys[texture] = samplerKey;
		return samplerKey;
	}


	public void Unload(Texture texture)
	{
		var samplerKey = _keys[texture];
		_keys.Remove(texture);
		graphicsApi.DeleteTexture(samplerKey.TextureId);
	}


	public void UnloadAll()
	{
		var textures = _keys.Keys.ToArray();
		foreach (var texture in textures)
		{
			Unload(texture);
		}
	}
}
