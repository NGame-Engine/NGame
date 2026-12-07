using Microsoft.Extensions.Logging;
using NGame.Assets;
using StbImageSharp;
using Texture = NGame.Engine.Texture;

namespace NGame.Platform.Desktop.Graphics.Apis;



internal class TextureAssetLoader(
	ILogger<TextureAssetLoader> logger,
	TextureRegistry textureRegistry,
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

		var textureBuilder = textureRegistry
			.CreateTexture()
			.WithSize(imageResult.Width, imageResult.Height)
			.WithData(imageResult.Data);

		if (texture.GenerateMipMap) textureBuilder.WithMipmaps();

		var samplerKey =
			textureBuilder
				.WithMinFilter(texture.MinFilter)
				.WithMaxFilter(texture.MagFilter)
				.WithWrapModeS(texture.WrapModeU)
				.WithWrapModeT(texture.WrapModeV)
				.Build();

		_keys[texture] = samplerKey;
		return samplerKey;
	}


	public void Unload(Texture texture)
	{
		var textureKey = _keys[texture];
		_keys.Remove(texture);
		textureRegistry.UnloadTexture(textureKey);
	}
}
