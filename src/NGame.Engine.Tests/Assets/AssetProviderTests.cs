using AwesomeAssertions;
using NGame.Assets;
using NGame.Assets.Storages;
using NSubstitute;

namespace NGame.Engine.Tests.Assets;



public class AssetProviderTests
{
	[Fact]
	public void GetAsset_CachesResult()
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
		var firstResult = assetProvider.GetAsset(discriminator, assetId);
		var secondResult = assetProvider.GetAsset(discriminator, assetId);


		// Assert
		firstResult.Should().Be(testAsset);
		secondResult.Should().Be(testAsset);
		storageRegistry.Received(1).GetAssetStorage(assetId);
		assetStorage.Received(1).GetAssetJson(assetId);
		serializerRegistry.Received(1).GetByDiscriminator(discriminator);
		assetSerializer.Received(1).Deserialize(json);
	}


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


	[Fact]
	public async Task GetAssetAsync_CachesResult()
	{
		// Arrange
		var assetId = Guid.Parse("b342374a-ae26-4788-b2b0-ee9e5831ea93");
		var json = "{}";
		var discriminator = "Abc";
		var testAsset = new Texture();

		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage.GetAssetJsonAsync(assetId, Arg.Any<CancellationToken>())
			.Returns(json);
		var storageRegistry = Substitute.For<IAssetStorageRegistry>();
		storageRegistry.GetAssetStorage(assetId).Returns(assetStorage);

		var assetSerializer = Substitute.For<IAssetSerializer>();
		assetSerializer.Deserialize(json).Returns(testAsset);
		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();
		serializerRegistry.GetByDiscriminator(discriminator).Returns(assetSerializer);

		var assetProvider = new AssetProvider(storageRegistry, serializerRegistry);


		// Act
		var firstResult = await assetProvider.GetAssetAsync(discriminator, assetId);
		var secondResult = await assetProvider.GetAssetAsync(discriminator, assetId);


		// Assert
		firstResult.Should().Be(testAsset);
		secondResult.Should().Be(testAsset);
		storageRegistry.Received(1).GetAssetStorage(assetId);
		await assetStorage.Received(1)
			.GetAssetJsonAsync(assetId, Arg.Any<CancellationToken>());
		serializerRegistry.Received(1).GetByDiscriminator(discriminator);
		assetSerializer.Received(1).Deserialize(json);
	}


	[Fact]
	public async Task GetAssetJsonAsync_HappyFlow_UsesStorage()
	{
		// Arrange
		var assetId = Guid.Parse("b342374a-ae26-4788-b2b0-ee9e5831ea93");
		var json = "{}";

		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage.GetAssetJsonAsync(assetId, Arg.Any<CancellationToken>())
			.Returns(json);
		var storageRegistry = Substitute.For<IAssetStorageRegistry>();
		storageRegistry.GetAssetStorage(Arg.Any<Guid>()).Returns(assetStorage);

		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();

		var assetProvider = new AssetProvider(storageRegistry, serializerRegistry);


		// Act
		var result = await assetProvider.GetAssetJsonAsync(assetId);


		// Assert
		result.Should().Be(json);
	}


	[Fact]
	public async Task GetDataAsync_HappyFlow_UsesStorage()
	{
		// Arrange
		var assetId = Guid.Parse("b342374a-ae26-4788-b2b0-ee9e5831ea93");
		var bytes = "{}"u8.ToArray();

		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage.GetDataAsync(assetId, Arg.Any<CancellationToken>()).Returns(bytes);
		var storageRegistry = Substitute.For<IAssetStorageRegistry>();
		storageRegistry.GetAssetStorage(Arg.Any<Guid>()).Returns(assetStorage);

		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();

		var assetProvider = new AssetProvider(storageRegistry, serializerRegistry);


		// Act
		var result = await assetProvider.GetDataAsync(assetId);


		// Assert
		result.Should().BeEquivalentTo(bytes);
	}
}
