using System.Drawing;
using Microsoft.Extensions.Logging;
using NGame.Assets;
using NGame.Engine;
using Silk.NET.OpenGL;
using StbImageSharp;
using NGWrapMode = NGame.Engine.TextureWrapMode;
using Texture = NGame.Engine.Texture;
using TextureWrapMode = Silk.NET.OpenGL.TextureWrapMode;

namespace NGame.Platform.Desktop.Graphics;



internal record TextureKey(uint TextureId, Size Size);



internal class TextureRegistry(
	ILogger<TextureRegistry> logger,
	GL gl,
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

		var textureId = gl.GenTexture();
		gl.ActiveTexture(TextureUnit.Texture0);
		gl.BindTexture(TextureTarget.Texture2D, textureId);

		gl.TexImage2D(
			TextureTarget.Texture2D,
			0,
			InternalFormat.Rgba,
			(uint)imageResult.Width,
			(uint)imageResult.Height,
			0,
			PixelFormat.Rgba,
			PixelType.UnsignedByte,
			(ReadOnlySpan<byte>)imageResult.Data
		);

		gl.TextureParameter(
			textureId,
			TextureParameterName.TextureWrapS,
			texture.WrapModeU switch
			{
				NGWrapMode.Repeat => (int)TextureWrapMode.Repeat,
				NGWrapMode.ClampToBorder => (int)TextureWrapMode.ClampToBorder,
				NGWrapMode.ClampToEdge => (int)TextureWrapMode.ClampToEdge,
				NGWrapMode.MirroredRepeat => (int)TextureWrapMode.MirroredRepeat,
				_ => throw new ArgumentOutOfRangeException()
			}
		);

		gl.TextureParameter(
			textureId,
			TextureParameterName.TextureWrapT,
			texture.WrapModeV switch
			{
				NGWrapMode.Repeat => (int)TextureWrapMode.Repeat,
				NGWrapMode.ClampToBorder => (int)TextureWrapMode.ClampToBorder,
				NGWrapMode.ClampToEdge => (int)TextureWrapMode.ClampToEdge,
				NGWrapMode.MirroredRepeat => (int)TextureWrapMode.MirroredRepeat,
				_ => throw new ArgumentOutOfRangeException()
			}
		);

		gl.TextureParameter(
			textureId,
			TextureParameterName.TextureMinFilter,
			texture.MinFilter switch
			{
				SamplerFilter.Nearest => (int)TextureMagFilter.Nearest,
				SamplerFilter.Linear => (int)TextureMagFilter.Linear,
				_ => throw new ArgumentOutOfRangeException()
			}
		);

		gl.TextureParameter(
			textureId,
			TextureParameterName.TextureMagFilter,
			texture.MagFilter switch
			{
				SamplerFilter.Nearest => (int)TextureMagFilter.Nearest,
				SamplerFilter.Linear => (int)TextureMagFilter.Linear,
				_ => throw new ArgumentOutOfRangeException()
			}
		);

		gl.GenerateMipmap(TextureTarget.Texture2D);


		var size = new Size(imageResult.Width, imageResult.Height);

		var samplerKey = new TextureKey(textureId, size);
		_keys[texture] = samplerKey;
		return samplerKey;
	}


	public void Unload(Texture texture)
	{
		var samplerKey = _keys[texture];
		_keys.Remove(texture);
		gl.DeleteTexture(samplerKey.TextureId);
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
