using AwesomeAssertions;
using NGame.Assets;
using NGame.Assets.Storages;
using NSubstitute;

namespace NGame.Engine.Tests.Assets;



public class AssetRegistryFactoryTests
{
	[Fact]
	public void Create_OneStorage_ResolvesItsAssets()
	{
		// Arrange
		var assetId = Guid.NewGuid();

		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage.AssetIds.Returns(new[] { assetId });

		var factory = new AssetRegistryFactory([assetStorage]);

		// Act
		var assetRegistry = factory.Create();


		// Assert
		assetRegistry.GetAssetStorage(assetId).Should().BeSameAs(assetStorage);
	}


	[Fact]
	public void Create_DuplicateAssetId_ThrowsNamingTheId()
	{
		// Arrange
		var assetId = Guid.NewGuid();

		var firstStorage = Substitute.For<IAssetStorage>();
		firstStorage.AssetIds.Returns(new[] { assetId });

		var secondStorage = Substitute.For<IAssetStorage>();
		secondStorage.AssetIds.Returns(new[] { assetId });

		var factory = new AssetRegistryFactory([firstStorage, secondStorage]);

		// Act
		var createRegistry = () =>
			factory.Create();


		// Assert
		createRegistry.Should()
			.Throw<InvalidOperationException>()
			.WithMessage($"*{assetId}*");
	}
}
