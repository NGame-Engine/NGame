using System.Drawing;
using NGame.Engine;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



public class TextureRegistry(GL gl, TextureApi textureApi)
{
	private readonly List<TextureKey> _textureKeys = [];
	
	public TextureKey LoadTexture(
		byte[] data, 
		int width, 
		int height,
		SamplerFilter minFilter,
		SamplerFilter magFilter,
		WrapMode wrapModeS,
		WrapMode wrapModeT,
		bool hasMipmap = true
		)
	{
		var textureId = textureApi.CreateTexture(width, height, data);

		textureApi.SetWrapMode(textureId, wrapModeS, wrapModeT);
		textureApi.SetFilters(textureId, minFilter, magFilter);

		if (hasMipmap)
		{
			textureApi.BindTexture(textureId);
			gl.GenerateMipmap(TextureTarget.Texture2D);
		}

		var size = new Size(width, height);
		var textureKey = new TextureKey(textureId, size);
		_textureKeys.Add(textureKey);
		return textureKey;
	}
	
	public void UnloadTexture(TextureKey textureKey)
	{
		if (!_textureKeys.Remove(textureKey))
		{
			throw new InvalidOperationException($"Texture {textureKey} not found");
		}

		gl.DeleteTexture(textureKey.Handle);
	}


	public void UnloadAllTextures()
	{
		var textureKeys = _textureKeys.ToList();
		_textureKeys.Clear();
		textureKeys.ForEach(x => gl.DeleteTexture(x.Handle));
	}
}
