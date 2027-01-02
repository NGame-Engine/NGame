using AwesomeAssertions;
using NGame.Platform.Android.Rendering;
using NGame.Rendering;

namespace NGame.Platform.Android.Tests.Rendering;



public class AndroidTextureFactorySwitcherTests
{
	[Fact]
	public void CreateTexture_BeforeAttachReturnsPlaceholder()
	{
		var switcher = new AndroidTextureFactorySwitcher();

		var texture = switcher.CreateTexture(
			4,
			5,
			TextureFormat.Rgba8,
			ReadOnlySpan<byte>.Empty,
			SamplerFilter.Linear,
			SamplerFilter.Linear,
			WrapMode.ClampToEdge,
			WrapMode.ClampToEdge,
			false
		);

		texture.Width.Should().Be(4);
		texture.Height.Should().Be(5);
		texture.Format.Should().Be(TextureFormat.Rgba8);
		texture.Dispose();
	}


	[Fact]
	public void CreateTexture_AfterAttachForwardsAndUpdateTextureReachesInner()
	{
		var inner = new RecordingFactory();
		var switcher = new AndroidTextureFactorySwitcher();
		switcher.Attach(inner);

		var texture = switcher.CreateTexture(
			2,
			2,
			TextureFormat.Rgba8,
			ReadOnlySpan<byte>.Empty,
			SamplerFilter.Linear,
			SamplerFilter.Nearest,
			WrapMode.Repeat,
			WrapMode.Repeat,
			true
		);
		switcher.UpdateTexture(texture, 1, 0, 1, 1, new byte[] { 1, 2, 3, 4 });

		inner.Created.Should().ContainSingle().Which.Should().BeSameAs(texture);
		inner.Updates.Should().ContainSingle();
	}


	[Fact]
	public void Detach_MakesNewTexturesPlaceholdersAndIgnoresUpdates()
	{
		var inner = new RecordingFactory();
		var switcher = new AndroidTextureFactorySwitcher();
		switcher.Attach(inner);
		var texture = switcher.CreateTexture(
			2,
			2,
			TextureFormat.Rgba8,
			ReadOnlySpan<byte>.Empty,
			SamplerFilter.Linear,
			SamplerFilter.Linear,
			WrapMode.Repeat,
			WrapMode.Repeat,
			false
		);

		switcher.Detach();
		switcher.UpdateTexture(texture, 0, 0, 1, 1, new byte[] { 1, 2, 3, 4 });
		var placeholder = switcher.CreateTexture(
			3,
			3,
			TextureFormat.Rgba8,
			ReadOnlySpan<byte>.Empty,
			SamplerFilter.Linear,
			SamplerFilter.Linear,
			WrapMode.Repeat,
			WrapMode.Repeat,
			false
		);

		placeholder.Should().NotBeSameAs(texture);
		placeholder.Width.Should().Be(3);
		inner.Created.Should().ContainSingle();
		inner.Updates.Should().BeEmpty();
	}



	private sealed class RecordingFactory : ITextureFactory
	{
		public List<ITexture2D> Created { get; } = [];
		public List<ITexture2D> Updates { get; } = [];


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
			Created.Add(texture);
			return texture;
		}


		public void UpdateTexture(
			ITexture2D texture,
			int x,
			int y,
			int width,
			int height,
			ReadOnlySpan<byte> pixels
		) =>
			Updates.Add(texture);
	}



	private sealed class FakeTexture(
		int width,
		int height,
		TextureFormat format
	) : ITexture2D
	{
		public int Width { get; } = width;
		public int Height { get; } = height;
		public TextureFormat Format { get; } = format;

		public void Dispose() { }
	}
}
