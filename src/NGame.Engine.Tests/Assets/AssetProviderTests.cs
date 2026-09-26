using AwesomeAssertions;
using NGame.Assets;
using NGame.Assets.Storages;
using NSubstitute;

namespace NGame.Engine.Tests.Assets;



public class AssetProviderTests
{
	[Fact]
	public void GetAsset_HappyFlow_UsesSerializer()
	{
		// Arrange
		var assetId = Guid.Parse("b342374a-ae26-4788-b2b0-ee9e5831ea93");
		var json = "{}";
		var discriminator = "Abc";
		var testAsset = new Texture();

		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage.GetAssetJson(assetId).Returns(json);
		var storageRegistry = Substitute.For<IAssetStorageRegistry>();
		storageRegistry.GetAssetStorage(assetId).Returns(assetStorage);

		var assetSerializer = Substitute.For<IAssetSerializer>();
		assetSerializer.Deserialize(json).Returns(testAsset);
		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();
		serializerRegistry.GetByDiscriminator(discriminator).Returns(assetSerializer);

		var assetProvider = new AssetProvider(storageRegistry, serializerRegistry);


		// Act
		var result = assetProvider.GetAsset(discriminator, assetId);


		// Assert
		result.Should().Be(testAsset);
	}


	[Fact]
	public void GetAssetT_HappyFlow_UsesSerializer()
	{
		// Arrange
		var assetId = Guid.Parse("b342374a-ae26-4788-b2b0-ee9e5831ea93");
		var json = "{}";
		var discriminator = AssetAttribute.GetDiscriminator(typeof(Texture));
		var testAsset = new Texture();

		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage.GetAssetJson(assetId).Returns(json);
		var storageRegistry = Substitute.For<IAssetStorageRegistry>();
		storageRegistry.GetAssetStorage(Arg.Any<Guid>()).Returns(assetStorage);

		var assetSerializer = Substitute.For<IAssetSerializer>();
		assetSerializer.Deserialize(json).Returns(testAsset);
		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();
		serializerRegistry.GetByDiscriminator(discriminator).Returns(assetSerializer);

		var assetProvider = new AssetProvider(storageRegistry, serializerRegistry);


		// Act
		var result = assetProvider.GetAsset<Texture>(assetId);


		// Assert
		result.Should().Be(testAsset);
	}


	[Fact]
	public void GetAssetJson_HappyFlow_UsesStorage()
	{
		// Arrange
		var assetId = Guid.Parse("b342374a-ae26-4788-b2b0-ee9e5831ea93");
		var json = "{}";

		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage.GetAssetJson(assetId).Returns(json);
		var storageRegistry = Substitute.For<IAssetStorageRegistry>();
		storageRegistry.GetAssetStorage(Arg.Any<Guid>()).Returns(assetStorage);

		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();

		var assetProvider = new AssetProvider(storageRegistry, serializerRegistry);


		// Act
		var result = assetProvider.GetAssetJson(assetId);


		// Assert
		result.Should().Be(json);
	}


	[Fact]
	public void GetData_HappyFlow_UsesStorage()
	{
		// Arrange
		var assetId = Guid.Parse("b342374a-ae26-4788-b2b0-ee9e5831ea93");
		var bytes = "{}"u8.ToArray();

		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage.GetData(assetId).Returns(bytes);
		var storageRegistry = Substitute.For<IAssetStorageRegistry>();
		storageRegistry.GetAssetStorage(Arg.Any<Guid>()).Returns(assetStorage);

		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();

		var assetProvider = new AssetProvider(storageRegistry, serializerRegistry);


		// Act
		var result = assetProvider.GetData(assetId);


		// Assert
		result.Should().BeEquivalentTo(bytes);
	}
}
