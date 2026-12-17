using System.Numerics;
using System.Runtime.InteropServices;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.Sprites;



internal class AtlasBuffer(
	TextureAssetLoader textureAssetLoader,
	GlBuffer glBuffer,
	int capacity
)
{
	private readonly List<Vector4> _spriteRectangles = new(capacity);
	private bool _gpuIsOutdated;

	private readonly Dictionary<Guid, AtlasSprites> _atlasSprites = [];
	private readonly Dictionary<Vector4, ushort> _spriteRectangleIndices = [];


	public bool AtlasIsLoaded(Guid atlasId) =>
		_atlasSprites.ContainsKey(atlasId);


	public uint GetTextureId(TextureAtlas textureAtlas)
	{
		var atlasId = textureAtlas.Id;
		var atlasSprite = _atlasSprites[atlasId];
		return atlasSprite.TextureId;
	}


	public ushort GetRectangleId(Guid atlasId, string spriteName)
	{
		var atlasSprites = _atlasSprites[atlasId];
		return atlasSprites.GetRectangleId(spriteName);
	}


	public void BindBufferBase()
	{
		glBuffer.BindBufferBase(1);
	}


	public void Delete()
	{
		glBuffer.Delete();
	}


	public void LoadAtlas(TextureAtlas textureAtlas)
	{
		var texture =
			textureAtlas.Texture
			?? throw new InvalidOperationException(
				$"TextureAtlas '{textureAtlas.Id}' has no Texture");

		var textureKey = textureAssetLoader.Get(texture);

		if (_atlasSprites.ContainsKey(textureAtlas.Id))
		{
			throw new InvalidOperationException(
				$"TextureAtlas '{textureAtlas.Id}' has already been loaded");
		}

		var atlasSprites = CreateAtlasSprites(textureAtlas, textureKey);
		_atlasSprites.Add(textureAtlas.Id, atlasSprites);

		if (_gpuIsOutdated) UploadToGpu();
	}


	private AtlasSprites CreateAtlasSprites(
		TextureAtlas textureAtlas,
		TextureKey textureKey
	)
	{
		var rectangleIds =
			textureAtlas
				.Sprites
				.ToDictionary(
					sprite => sprite.Name,
					sprite => GetSpriteRectangleIndex(sprite.Bounds, textureKey.Size)
				);

		return new AtlasSprites(textureAtlas.Id, textureKey.Handle, rectangleIds);
	}


	private ushort GetSpriteRectangleIndex(IntVector4 bounds, IntVector2 size)
	{
		var uv =
			new Vector4(
				(float)bounds.X / size.X,
				(float)bounds.Y / size.Y,
				(float)bounds.Width / size.X,
				(float)bounds.Height / size.Y
			);
		if (_spriteRectangleIndices.TryGetValue(uv, out var index)) return index;

		index = (ushort)_spriteRectangles.Count;
		if (index >= capacity)
		{
			throw new InvalidOperationException(
				$"Unable to handle more than {capacity} different sprite rectangles");
		}

		_spriteRectangles.Add(uv);
		_gpuIsOutdated = true;
		_spriteRectangleIndices.Add(uv, index);

		return index;
	}


	private void UploadToGpu()
	{
		glBuffer.UpdateData(CollectionsMarshal.AsSpan(_spriteRectangles));

		_gpuIsOutdated = false;
	}
}
