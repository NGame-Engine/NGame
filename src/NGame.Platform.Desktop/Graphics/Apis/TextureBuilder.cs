using NGame.Rendering;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



internal class TextureBuilder(
	LowLevelCalls lowLevelCalls,
	Action<TextureKey> buildCallback
)
{
	private uint _width;
	private uint _height;
	private byte[]? _data;
	private TextureMinFilter _minFilter = TextureMinFilter.NearestMipmapLinear;
	private TextureMagFilter _magFilter = TextureMagFilter.Linear;
	private TextureWrapMode _wrapModeS = TextureWrapMode.Repeat;
	private TextureWrapMode _wrapModeT = TextureWrapMode.Repeat;
	private bool _hasMipmaps;


	public TextureBuilder WithSize(int width, int height)
	{
		_width = (uint)width;
		_height = (uint)height;
		return this;
	}


	public TextureBuilder WithData(byte[] data)
	{
		_data = data;
		return this;
	}


	public TextureBuilder WithMipmaps()
	{
		_hasMipmaps = true;
		return this;
	}


	public TextureBuilder WithMinFilter(SamplerFilter filter)
	{
		_minFilter = filter.ToSilkNetMin();
		return this;
	}


	public TextureBuilder WithMaxFilter(SamplerFilter filter)
	{
		_magFilter = filter.ToSilkNetMag();
		return this;
	}


	public TextureBuilder WithWrapModeS(WrapMode wrapMode)
	{
		_wrapModeS = wrapMode.ToSilkNet();
		return this;
	}


	public TextureBuilder WithWrapModeT(WrapMode wrapMode)
	{
		_wrapModeT = wrapMode.ToSilkNet();
		return this;
	}


	public TextureKey Build()
	{
		var handle =
			lowLevelCalls.CreateTexture(
				_width,
				_height,
				_data,
				(int)_minFilter,
				(int)_magFilter,
				(int)_wrapModeS,
				(int)_wrapModeT
			);

		if (_hasMipmaps) lowLevelCalls.GenerateMipmap();

		var textureKey = new TextureKey(handle, _width, _height);
		buildCallback(textureKey);
		return textureKey;
	}
}
