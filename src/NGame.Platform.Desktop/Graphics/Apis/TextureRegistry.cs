namespace NGame.Platform.Desktop.Graphics.Apis;



internal class TextureRegistry(LowLevelCalls lowLevelCalls)
{
	private readonly List<TextureKey> _textureKeys = [];

	public TextureBuilder CreateTexture() => new(lowLevelCalls, _textureKeys.Add);


	public void UnloadTexture(TextureKey textureKey)
	{
		if (!_textureKeys.Remove(textureKey))
		{
			throw new InvalidOperationException($"Texture {textureKey} not found");
		}

		lowLevelCalls.DeleteTextures([textureKey.Handle]);
	}


	public void UnloadAllTextures()
	{
		var textureHandles =
			_textureKeys
				.Select(x => x.Handle)
				.ToArray();

		_textureKeys.Clear();
		lowLevelCalls.DeleteTextures(textureHandles);
	}
}
