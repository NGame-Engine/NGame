using System.Drawing;
using AwesomeAssertions;
using NGame.Engine;
using NGame.Plugin.MyraUI;
using NGame.Rendering;

namespace NGame.Plugin.MyraUI.Tests;



public class MyraTexture2DManagerTests
{
	[Fact]
	public void CreateTexture_ReturnsEngineTextureWithLinearClampSampling()
	{
		var factory = new FakeTextureFactory();
		var manager = new MyraTexture2DManager(factory);

		var created = manager.CreateTexture(64, 32);

		created.Should().BeSameAs(factory.CreatedTexture);
		manager.GetTextureSize(created).Should().Be(new Point(64, 32));
		factory.LastFormat.Should().Be(TextureFormat.Rgba8);
		factory.LastMinFilter.Should().Be(SamplerFilter.Linear);
		factory.LastMagFilter.Should().Be(SamplerFilter.Linear);
		factory.LastWrapModeU.Should().Be(WrapMode.ClampToEdge);
		factory.LastWrapModeV.Should().Be(WrapMode.ClampToEdge);
	}


	[Fact]
	public void SetTextureData_UpdatesRegionThroughFactory()
	{
		var factory = new FakeTextureFactory();
		var manager = new MyraTexture2DManager(factory);
		var created = manager.CreateTexture(64, 32);

		manager.SetTextureData(created, new Rectangle(1, 2, 2, 2), new byte[16]);

		factory.LastUpdate.Should().Be((1, 2, 2, 2, 16));
	}


	[Fact]
	public void Dispose_DisposesCreatedTextures()
	{
		var factory = new FakeTextureFactory();
		var manager = new MyraTexture2DManager(factory);
		manager.CreateTexture(4, 4);

		manager.Dispose();

		factory.CreatedTexture.Disposed.Should().BeTrue();
	}



	private sealed class FakeTextureFactory : ITextureFactory
	{
		public FakeTexture CreatedTexture { get; } = new();
		public TextureFormat LastFormat { get; private set; }
		public SamplerFilter LastMinFilter { get; private set; }
		public SamplerFilter LastMagFilter { get; private set; }
		public WrapMode LastWrapModeU { get; private set; }
		public WrapMode LastWrapModeV { get; private set; }
		public (int X, int Y, int Width, int Height, int Length)? LastUpdate { get; private set; }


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
			LastFormat = format;
			LastMinFilter = minFilter;
			LastMagFilter = magFilter;
			LastWrapModeU = wrapModeU;
			LastWrapModeV = wrapModeV;
			CreatedTexture.Width = width;
			CreatedTexture.Height = height;
			return CreatedTexture;
		}


		public void UpdateTexture(
				ITexture2D texture,
				int x,
				int y,
				int width,
				int height,
				ReadOnlySpan<byte> pixels
		) =>
				LastUpdate = (x, y, width, height, pixels.Length);
	}



	private sealed class FakeTexture : ITexture2D
	{
		public int Width { get; set; }
		public int Height { get; set; }
		public TextureFormat Format => TextureFormat.Rgba8;
		public bool Disposed { get; private set; }


		public void Dispose() => Disposed = true;
	}
}
