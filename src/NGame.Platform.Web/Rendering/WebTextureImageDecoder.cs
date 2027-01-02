using NGame.Rendering;
using StbImageSharp;

namespace NGame.Platform.Web.Rendering;



internal sealed class WebTextureImageDecoder : ITextureImageDecoder
{
	public DecodedTextureImage Decode(ReadOnlySpan<byte> encodedData)
	{
		var image = ImageResult.FromMemory(
			encodedData.ToArray(),
			ColorComponents.RedGreenBlueAlpha
		);

		return new DecodedTextureImage(
			image.Width,
			image.Height,
			image.Data
		);
	}
}
