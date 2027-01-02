using AwesomeAssertions;
using NGame.Assets;
using NGame.Rendering;
using NSubstitute;

namespace NGame.Engine.Tests.Rendering;



public class AssetTextureCacheTests
{
	[Fact]
	public void Get_LoadsTextureOnceAndReusesIt()
	{
		var textureId = Guid.NewGuid();
		var texture = new Texture
		{
			Id = textureId,
			MinFilter = SamplerFilter.Linear,
			MagFilter = SamplerFilter.Nearest,
			WrapModeU = WrapMode.ClampToEdge,
			WrapModeV = WrapMode.Repeat,
			GenerateMipMap = true,
		};
		var assetProvider = Substitute.For<IAssetProvider>();
		assetProvider.GetData(textureId).Returns([1, 2, 3]);
		var factory = new RecordingTextureFactory();
		var decoder = new FakeImageDecoder();
		using var cache = new AssetTextureCache(assetProvider, factory, decoder);

		var first = cache.Get(texture);
		var second = cache.Get(texture);

		second.Should().BeSameAs(first);
		factory.Creates.Should().ContainSingle();
		factory.Creates[0].Width.Should().Be(8);
		factory.Creates[0].Height.Should().Be(8);
		factory.Creates[0].MinFilter.Should().Be(SamplerFilter.Linear);
		factory.Creates[0].MagFilter.Should().Be(SamplerFilter.Nearest);
		factory.Creates[0].WrapModeU.Should().Be(WrapMode.ClampToEdge);
		factory.Creates[0].WrapModeV.Should().Be(WrapMode.Repeat);
		factory.Creates[0].GenerateMipmaps.Should().BeTrue();
		assetProvider.Received(1).GetData(textureId);
		decoder.Decodes.Should().Be(1);
	}


	[Fact]
	public void Restore_ReFetchesAndRecreatesTextures()
	{
		var textureId = Guid.NewGuid();
		var texture = new Texture { Id = textureId };
		var assetProvider = Substitute.For<IAssetProvider>();
		assetProvider.GetData(textureId).Returns([1, 2, 3]);
		var factory = new RecordingTextureFactory();
		var decoder = new FakeImageDecoder();
		using var cache = new AssetTextureCache(assetProvider, factory, decoder);
		var first = cache.Get(texture);

		cache.Restore();

		var restored = cache.Get(texture);
		restored.Should().NotBeSameAs(first);
		factory.Creates.Should().HaveCount(2);
		assetProvider.Received(2).GetData(textureId);
		decoder.Decodes.Should().Be(2);
	}


	[Fact]
	public void Get_WithRetainingFactory_CreatesAssetTextureOnInnerFactory()
	{
		var textureId = Guid.NewGuid();
		var texture = new Texture { Id = textureId };
		var assetProvider = Substitute.For<IAssetProvider>();
		assetProvider.GetData(textureId).Returns([1, 2, 3]);
		var inner = new RecordingTextureFactory();
		using var retaining = new RetainingTextureFactory(inner);
		using var cache = new AssetTextureCache(
			assetProvider,
			retaining,
			new FakeImageDecoder()
		);

		var result = cache.Get(texture);

		result.Should().BeSameAs(inner.LastTexture);
	}
}
