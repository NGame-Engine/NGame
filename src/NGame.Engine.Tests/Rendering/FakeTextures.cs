using NGame.Rendering;

namespace NGame.Engine.Tests.Rendering;



internal sealed class FakeTexture(
	int width,
	int height,
	TextureFormat format
) : ITexture2D
{
	public int Width { get; } = width;
	public int Height { get; } = height;
	public TextureFormat Format { get; } = format;
	public bool Disposed { get; private set; }


	public void Dispose() => Disposed = true;
}



internal sealed class RecordingTextureFactory : ITextureFactory
{
	public List<CreateCall> Creates { get; } = [];
	public List<UpdateCall> Updates { get; } = [];

	public FakeTexture LastTexture => Creates[^1].Texture;


	public ITexture2D CreateTexture(
		int width,
		int height,
		TextureFormat format,
		ReadOnlySpan<byte> pixels,
		SamplerFilter minFilter,
		SamplerFilter magFilter,
		WrapMode wrapModeU,
		WrapMode wrapModeV,
		bool generateMipmaps
	)
	{
		var texture = new FakeTexture(width, height, format);
		Creates.Add(new CreateCall(
			texture,
			width,
			height,
			format,
			pixels.ToArray(),
			minFilter,
			magFilter,
			wrapModeU,
			wrapModeV,
			generateMipmaps
		));
		return texture;
	}


	public void UpdateTexture(
		ITexture2D texture,
		int x,
		int y,
		int width,
		int height,
		ReadOnlySpan<byte> pixels
	)
	{
		Updates.Add(new UpdateCall(
			texture,
			x,
			y,
			width,
			height,
			pixels.ToArray()
		));
	}
}



internal sealed record CreateCall(
	FakeTexture Texture,
	int Width,
	int Height,
	TextureFormat Format,
	byte[] Pixels,
	SamplerFilter MinFilter,
	SamplerFilter MagFilter,
	WrapMode WrapModeU,
	WrapMode WrapModeV,
	bool GenerateMipmaps
);



internal sealed record UpdateCall(
	ITexture2D Texture,
	int X,
	int Y,
	int Width,
	int Height,
	byte[] Pixels
);



internal sealed class FakeImageDecoder : ITextureImageDecoder
{
	public int Decodes { get; private set; }


	public DecodedTextureImage Decode(ReadOnlySpan<byte> encodedData)
	{
		Decodes++;
		return new DecodedTextureImage(8, 8, new byte[8 * 8 * 4]);
	}
}
