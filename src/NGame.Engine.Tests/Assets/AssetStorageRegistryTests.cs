using AwesomeAssertions;
using NGame.Assets;
using NGame.Assets.Storages;
using NSubstitute;

namespace NGame.Engine.Tests.Assets;



public class AssetStorageRegistryTests
{
	[Fact]
	public void GetAssetStorage_NoStorage_ThrowsException()
	{
		// Arrange
		var assetProvider = new AssetStorageRegistry([]);

		// Act
		var getResult = () =>
			assetProvider.GetAssetStorage(Guid.Empty);


		// Assert
		getResult.Should().Throw<InvalidOperationException>();
	}


	[Fact]
	public void GetAssetStorage_NoFittingStorage_ThrowsException()
	{
		// Arrange
		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage.HasAsset(Arg.Any<Guid>()).Returns(false);
		var assetProvider = new AssetStorageRegistry([assetStorage]);

		// Act
		var getResult = () =>
			assetProvider.GetAssetStorage(Guid.Empty);


		// Assert
		getResult.Should().Throw<InvalidOperationException>();
	}


	[Fact]
	public void GetAssetStorage_FittingStorage_ReturnsResult()
	{
		// Arrange
		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage.HasAsset(Arg.Any<Guid>()).Returns(true);
		var assetProvider = new AssetStorageRegistry([assetStorage]);

		// Act
		var result = assetProvider.GetAssetStorage(Guid.Empty);


		// Assert
		result.Should().Be(assetStorage);
	}
}
