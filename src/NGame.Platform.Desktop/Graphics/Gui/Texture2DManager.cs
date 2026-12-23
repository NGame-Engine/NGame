using System.Drawing;
using FontStashSharp.Interfaces;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.Gui;



internal class Texture2DManager(
	TextureRegistry textureRegistry,
	LowLevelCalls lowLevelCalls
	) : ITexture2DManager
{
	public object CreateTexture(int width, int height) =>
		textureRegistry
			.CreateTexture()
			.WithSize(width, height)
			.WithMinFilter(SamplerFilter.Linear)
			.WithMaxFilter(SamplerFilter.Linear)
			.WithWrapModeS(WrapMode.ClampToEdge)
			.WithWrapModeT(WrapMode.ClampToEdge)
			.Build();


	public Point GetTextureSize(object texture)
	{
		var textureKey = (TextureKey)texture;
		return new Point((int)textureKey.Width, (int)textureKey.Height);
	}


	public void SetTextureData(object texture, Rectangle bounds, byte[] data)
	{
		var textureKey = (TextureKey)texture;

		lowLevelCalls.UpdateTextureData(
			textureKey.Handle,
			bounds.X,
			bounds.Y,
			(uint)bounds.Width,
			(uint)bounds.Height,
			data
			);
	}
}
