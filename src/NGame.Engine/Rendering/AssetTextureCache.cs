using NGame.Assets;
using NGame.Engine;

namespace NGame.Rendering;



/// <summary>
/// Resolves NGame texture assets through an <see cref="IAssetProvider"/> and
/// keeps their platform textures alive. After context loss, call
/// <see cref="Restore"/> to re-fetch every texture from its asset.
/// </summary>
public sealed class AssetTextureCache(
	IAssetProvider assetProvider,
	ITextureFactory textureFactory,
	ITextureImageDecoder imageDecoder
) : IDisposable
{
	private readonly Dictionary<Texture, ITexture2D> _textures = [];
	private readonly ITextureFactory _textureFactory =
		textureFactory is RetainingTextureFactory retaining
			? retaining.Inner
			: textureFactory;


	public ITexture2D Get(Texture texture)
	{
		if (_textures.TryGetValue(texture, out var existing))
		{
			return existing;
		}

		var created = Load(texture);
		_textures.Add(texture, created);
		return created;
	}


	public void Restore()
	{
		foreach (var (texture, _) in _textures.ToArray())
		{
			_textures[texture] = Load(texture);
		}
	}


	public void Dispose()
	{
		foreach (var texture in _textures.Values)
		{
			texture.Dispose();
		}

		_textures.Clear();
	}


	private ITexture2D Load(Texture texture)
	{
		var encodedData = assetProvider.GetData(texture.Id);
		var image = imageDecoder.Decode(encodedData);

		return _textureFactory.CreateTexture(
			image.Width,
			image.Height,
			TextureFormat.Rgba8,
			image.RgbaPixels,
			texture.MinFilter,
			texture.MagFilter,
			texture.WrapModeU,
			texture.WrapModeV,
			texture.GenerateMipMap
		);
	}
}
