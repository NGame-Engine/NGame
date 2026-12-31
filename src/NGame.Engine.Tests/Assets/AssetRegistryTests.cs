using AwesomeAssertions;
using NGame.Assets;
using NGame.Assets.Storages;
using NSubstitute;

namespace NGame.Engine.Tests.Assets;



public class AssetRegistryTests
{
	[Fact]
	public void GetAssetStorage_NoStorage_ThrowsException()
	{
		// Arrange
		var assetRegistry = new AssetRegistry([]);

		// Act
		var getResult = () =>
			assetRegistry.GetAssetStorage(Guid.Empty);


		// Assert
		getResult.Should().Throw<InvalidOperationException>();
	}


	[Fact]
	public void GetAssetStorage_NoFittingStorage_ThrowsException()
	{
		// Arrange
		var assetStorage = Substitute.For<IAssetStorage>();
		var assetRegistry = new AssetRegistry(
			new Dictionary<Guid, IAssetStorage> { [Guid.NewGuid()] = assetStorage }
		);

		// Act
		var getResult = () =>
			assetRegistry.GetAssetStorage(Guid.Empty);


		// Assert
		getResult.Should().Throw<InvalidOperationException>();
	}


	[Fact]
	public void GetAssetStorage_FittingStorage_ReturnsResult()
	{
		// Arrange
		var assetStorage = Substitute.For<IAssetStorage>();
		var assetRegistry = new AssetRegistry(
			new Dictionary<Guid, IAssetStorage> { [Guid.Empty] = assetStorage }
		);

		// Act
		var result = assetRegistry.GetAssetStorage(Guid.Empty);


		// Assert
		result.Should().BeSameAs(assetStorage);
	}


	[Fact]
	public void TryGetValue_AssetWasNotSet_ReturnsFalse()
	{
		// Arrange
		var assetRegistry = new AssetRegistry([]);

		// Act
		var result = assetRegistry.TryGetValue(Guid.Empty, out var cachedAsset);


		// Assert
		result.Should().BeFalse();
		cachedAsset.Should().BeNull();
	}


	[Fact]
	public void TryGetValue_AssetWasSet_ReturnsAsset()
	{
		// Arrange
		var assetId = Guid.NewGuid();
		var asset = new Texture();
		var assetRegistry = new AssetRegistry([]);

		assetRegistry.Set(assetId, asset);

		// Act
		var result = assetRegistry.TryGetValue(assetId, out var cachedAsset);


		// Assert
		result.Should().BeTrue();
		cachedAsset.Should().BeSameAs(asset);
	}


	[Fact]
	public async Task GetOrAdd_AssetIsCached_DoesNotInvokeFactory()
	{
		// Arrange
		var assetId = Guid.NewGuid();
		var asset = new Texture();
		var assetRegistry = new AssetRegistry([]);
		assetRegistry.Set(assetId, asset);
		var factoryWasInvoked = false;

		// Act
		var result = await assetRegistry.GetOrAdd(
			assetId,
			_ =>
			{
				factoryWasInvoked = true;
				return Task.FromResult<Asset?>(null);
			}
		);


		// Assert
		result.Should().BeSameAs(asset);
		factoryWasInvoked.Should().BeFalse();
	}


	[Fact]
	public async Task GetOrAdd_LoadIsPending_ReturnsSameTask()
	{
		// Arrange
		var assetId = Guid.NewGuid();
		var assetRegistry = new AssetRegistry([]);
		var completion = new TaskCompletionSource<Asset?>();

		var firstResult = assetRegistry.GetOrAdd(assetId, _ => completion.Task);

		// Act
		var secondResult = assetRegistry.GetOrAdd(
			assetId,
			_ => Task.FromResult<Asset?>(new Texture())
		);

		// Assert
		secondResult.Should().BeSameAs(firstResult);

		completion.SetResult(new Texture());
		await firstResult;
	}


	[Fact]
	public void ReserveLoads_CachedAsset_IsSkipped()
	{
		// Arrange
		var cachedId = Guid.NewGuid();
		var pendingId = Guid.NewGuid();
		var assetRegistry = new AssetRegistry([]);
		assetRegistry.Set(cachedId, new Texture());

		// Act
		var pending = assetRegistry.ReserveLoads([
			new AssetReference("Cached", cachedId),
			new AssetReference("Pending", pendingId),
		]);


		// Assert
		pending.Should().ContainSingle();
		pending[0].Reference.Id.Should().Be(pendingId);
	}


	[Fact]
	public void ReserveLoads_LoadIsAlreadyPending_IsSkipped()
	{
		// Arrange
		var assetId = Guid.NewGuid();
		var assetRegistry = new AssetRegistry([]);
		var reference = new AssetReference("Abc", assetId);

		assetRegistry.ReserveLoads([reference]);

		// Act
		var pending = assetRegistry.ReserveLoads([reference]);


		// Assert
		pending.Should().BeEmpty();
	}


	[Fact]
	public void TryRemovePending_LoadIsPending_AllowsReservingAgain()
	{
		// Arrange
		var assetId = Guid.NewGuid();
		var assetRegistry = new AssetRegistry([]);
		var reference = new AssetReference("Abc", assetId);

		assetRegistry.ReserveLoads([reference]);

		// Act
		var removed = assetRegistry.TryRemovePending(assetId);
		var pending = assetRegistry.ReserveLoads([reference]);


		// Assert
		removed.Should().BeTrue();
		pending.Should().ContainSingle();
	}


	[Fact]
	public void TryRemovePending_LoadIsNotPending_ReturnsFalse()
	{
		// Arrange
		var assetRegistry = new AssetRegistry([]);

		// Act
		var result = assetRegistry.TryRemovePending(Guid.Empty);


		// Assert
		result.Should().BeFalse();
	}
}
