namespace NGame.Platform.Desktop.Graphics.Sprites;



internal sealed class AtlasSprites(
	Guid textureAtlasId,
	uint textureId,
	Dictionary<string, ushort> spriteRectangleIds
)
{
	public uint TextureId { get; } = textureId;

	public Dictionary<string, ushort> SpriteRectangleIds { get; } = spriteRectangleIds;


	public ushort GetRectangleId(string spriteName)
	{
		if (SpriteRectangleIds.TryGetValue(spriteName, out var rectangleId))
		{
			return rectangleId;
		}

		throw new InvalidOperationException(
			$"'{spriteName}' is not in TextureAtlas {textureAtlasId}");
	}
}
