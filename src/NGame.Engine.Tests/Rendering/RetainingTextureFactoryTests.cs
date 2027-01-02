using AwesomeAssertions;
using NGame.Rendering;

namespace NGame.Engine.Tests.Rendering;



public class RetainingTextureFactoryTests
{
	[Fact]
	public void Restore_RecreatesTextureWithUpdatedPixels()
	{
		var inner = new RecordingTextureFactory();
		using var factory = new RetainingTextureFactory(inner);
		var initialPixels = Enumerable.Range(0, 16).Select(x => (byte)x).ToArray();
		var texture = factory.CreateTexture(
			2,
			2,
			TextureFormat.Rgba8,
			initialPixels,
			SamplerFilter.Linear,
			SamplerFilter.Nearest,
			WrapMode.ClampToEdge,
			WrapMode.Repeat,
			false
		);
		var updatedPixels = new byte[] { 101, 102, 103, 104, 105, 106, 107, 108 };
		factory.UpdateTexture(texture, 1, 0, 1, 2, updatedPixels);
		var proxy = texture.Should().BeAssignableTo<ITexture2DProxy>().Subject;
		proxy.InnerTexture.Should().BeSameAs(inner.Creates[0].Texture);

		factory.Restore();
		proxy.InnerTexture.Should().BeSameAs(inner.Creates[1].Texture);
		factory.UpdateTexture(texture, 0, 0, 1, 1, new byte[] { 9, 10, 11, 12 });

		inner.Creates.Should().HaveCount(2);
		var restoredPixels = inner.Creates[1].Pixels;
		restoredPixels[4].Should().Be(101);
		restoredPixels[7].Should().Be(104);
		restoredPixels[12].Should().Be(105);
		restoredPixels[15].Should().Be(108);
		inner.Updates.Should().HaveCount(2);
		inner.Updates[1].Texture.Should().BeSameAs(inner.Creates[1].Texture);
	}


	[Fact]
	public void UpdateTexture_AllowsTrailingBytes()
	{
		var inner = new RecordingTextureFactory();
		using var factory = new RetainingTextureFactory(inner);
		var texture = factory.CreateTexture(
			1,
			1,
			TextureFormat.Rgba8,
			ReadOnlySpan<byte>.Empty,
			SamplerFilter.Linear,
			SamplerFilter.Linear,
			WrapMode.Repeat,
			WrapMode.Repeat,
			false
		);

		factory.UpdateTexture(
			texture,
			0,
			0,
			1,
			1,
			new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }
		);
		factory.Restore();

		inner.Creates[1].Pixels.Should().Equal(1, 2, 3, 4);
	}


	[Fact]
	public void UpdateTexture_RejectsForeignTexture()
	{
		var inner = new RecordingTextureFactory();
		using var factory = new RetainingTextureFactory(inner);
		var foreign = new FakeTexture(2, 2, TextureFormat.Rgba8);

		var act = () => factory.UpdateTexture(
			foreign,
			0,
			0,
			1,
			1,
			new byte[4]
		);

		act.Should().Throw<ArgumentException>();
	}


	[Fact]
	public void Dispose_DisposesCurrentInnerTextures()
	{
		var inner = new RecordingTextureFactory();
		var factory = new RetainingTextureFactory(inner);
		factory.CreateTexture(
			1,
			1,
			TextureFormat.Rgba8,
			ReadOnlySpan<byte>.Empty,
			SamplerFilter.Linear,
			SamplerFilter.Linear,
			WrapMode.Repeat,
			WrapMode.Repeat,
			false
		);

		factory.Dispose();

		inner.LastTexture.Disposed.Should().BeTrue();
	}
}
