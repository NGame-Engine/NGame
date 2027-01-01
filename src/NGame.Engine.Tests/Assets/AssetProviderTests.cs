using System.Text;
using AwesomeAssertions;
using NGame.Assets;
using NGame.Assets.Storages;
using NSubstitute;
using NSubstitute.Core;

namespace NGame.Engine.Tests.Assets;



public class AssetProviderTests
{
	[Fact]
	public void GetAsset_CachesResult()
	{
		// Arrange
		var assetId = Guid.Parse("b342374a-ae26-4788-b2b0-ee9e5831ea93");
		var json = "{}"u8.ToArray();
		var discriminator = "Abc";
		var testAsset = new Texture();

		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage
			.GetAssetJson(Arg.Any<IEnumerable<Guid>>())
			.Returns(call => JsonFor(call, json));

		var assetSerializer = Substitute.For<IAssetSerializer>();
		assetSerializer.Deserialize(json).Returns(testAsset);
		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();
		serializerRegistry.GetByDiscriminator(discriminator).Returns(assetSerializer);

		var assetProvider = new AssetProvider(
			RegistryWith((assetId, assetStorage)),
			serializerRegistry
		);


		// Act
		var firstResult = assetProvider.GetAsset(discriminator, assetId);
		var secondResult = assetProvider.GetAsset(discriminator, assetId);


		// Assert
		firstResult.Should().Be(testAsset);
		secondResult.Should().Be(testAsset);
		assetStorage.Received(1).GetAssetJson(
			Arg.Is<IEnumerable<Guid>>(ids => ids.Single() == assetId));
		serializerRegistry.Received(1).GetByDiscriminator(discriminator);
		assetSerializer.Received(1).Deserialize(json);
	}


	[Fact]
	public void GetAsset_HappyFlow_UsesSerializer()
	{
		// Arrange
		var assetId = Guid.Parse("b342374a-ae26-4788-b2b0-ee9e5831ea93");
		var json = "{}"u8.ToArray();
		var discriminator = "Abc";
		var testAsset = new Texture();

		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage
			.GetAssetJson(Arg.Any<IEnumerable<Guid>>())
			.Returns(call => JsonFor(call, json));

		var assetSerializer = Substitute.For<IAssetSerializer>();
		assetSerializer.Deserialize(json).Returns(testAsset);
		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();
		serializerRegistry.GetByDiscriminator(discriminator).Returns(assetSerializer);

		var assetProvider = new AssetProvider(
			RegistryWith((assetId, assetStorage)),
			serializerRegistry
		);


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

		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();

		var assetProvider = new AssetProvider(
			RegistryWith((assetId, assetStorage)),
			serializerRegistry
		);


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
		var json = "{}"u8.ToArray();
		var discriminator = "Abc";
		var testAsset = new Texture();

		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage
			.GetAssetJsonAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
			.Returns(call => Task.FromResult(JsonFor(call, json)));

		var assetSerializer = Substitute.For<IAssetSerializer>();
		assetSerializer.Deserialize(json).Returns(testAsset);
		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();
		serializerRegistry.GetByDiscriminator(discriminator).Returns(assetSerializer);

		var assetProvider = new AssetProvider(
			RegistryWith((assetId, assetStorage)),
			serializerRegistry
		);


		// Act
		var firstResult = await assetProvider.GetAssetAsync(discriminator, assetId);
		var secondResult = await assetProvider.GetAssetAsync(discriminator, assetId);


		// Assert
		firstResult.Should().Be(testAsset);
		secondResult.Should().Be(testAsset);
		await assetStorage.Received(1).GetAssetJsonAsync(
			Arg.Is<IEnumerable<Guid>>(ids => ids.Single() == assetId),
			Arg.Any<CancellationToken>());
		serializerRegistry.Received(1).GetByDiscriminator(discriminator);
		assetSerializer.Received(1).Deserialize(json);
	}


	[Fact]
	public async Task GetAssetJsonAsync_HappyFlow_UsesStorage()
	{
		// Arrange
		var assetId = Guid.Parse("b342374a-ae26-4788-b2b0-ee9e5831ea93");
		var json = "{}"u8.ToArray();

		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage
			.GetAssetJsonAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
			.Returns(call => Task.FromResult(JsonFor(call, json)));

		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();

		var assetProvider = new AssetProvider(
			RegistryWith((assetId, assetStorage)),
			serializerRegistry
		);


		// Act
		var result = await assetProvider.GetAssetJsonAsync(assetId);


		// Assert
		result.Should().BeEquivalentTo(json);
	}


	[Fact]
	public async Task GetDataAsync_HappyFlow_UsesStorage()
	{
		// Arrange
		var assetId = Guid.Parse("b342374a-ae26-4788-b2b0-ee9e5831ea93");
		var bytes = "{}"u8.ToArray();

		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage.GetDataAsync(assetId, Arg.Any<CancellationToken>()).Returns(bytes);

		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();

		var assetProvider = new AssetProvider(
			RegistryWith((assetId, assetStorage)),
			serializerRegistry
		);


		// Act
		var result = await assetProvider.GetDataAsync(assetId);


		// Assert
		result.Should().BeEquivalentTo(bytes);
	}


	[Fact]
	public async Task GetAssetAsync_JsonWithReference_PreloadsReferencedAsset()
	{
		// Arrange
		var outerId = Guid.Parse("5b8c8a0e-1f9e-4f0e-8a5e-8f1c2a4a0b11");
		var innerId = Guid.Parse("c3d0e6f1-2a3b-4c5d-9e6f-7a8b9c0d1e2f");
		const string outerDiscriminator = "Outer";
		const string innerDiscriminator = "Inner";

		var outerJson = Encoding.UTF8.GetBytes(
			$$"""
			{ "Id": "{{outerId}}", "Texture": { "$asset": "{{innerDiscriminator}}", "Id": "{{innerId}}" } }
			"""
		);
		var innerJson = "{}"u8.ToArray();

		var outerStorage = Substitute.For<IAssetStorage>();
		outerStorage
			.GetAssetJsonAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
			.Returns(call => Task.FromResult(JsonFor(call, outerJson)));

		var innerStorage = Substitute.For<IAssetStorage>();
		innerStorage
			.GetAssetJsonAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
			.Returns(call => Task.FromResult(JsonFor(call, innerJson)));

		var outerSerializer = Substitute.For<IAssetSerializer>();
		outerSerializer.Deserialize(outerJson).Returns(new Texture { Id = outerId });

		var innerSerializer = Substitute.For<IAssetSerializer>();
		innerSerializer.Deserialize(innerJson).Returns(new Texture { Id = innerId });

		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();
		serializerRegistry.GetByDiscriminator(outerDiscriminator).Returns(outerSerializer);
		serializerRegistry.GetByDiscriminator(innerDiscriminator).Returns(innerSerializer);

		var assetProvider = new AssetProvider(
			RegistryWith((outerId, outerStorage), (innerId, innerStorage)),
			serializerRegistry
		);

		// Act
		var result = await assetProvider.GetAssetAsync(outerDiscriminator, outerId);

		// Assert
		result.Should().NotBeNull();
		await innerStorage.Received(1).GetAssetJsonAsync(
			Arg.Is<IEnumerable<Guid>>(ids => ids.Single() == innerId),
			Arg.Any<CancellationToken>());

		// The reference was preloaded, so a synchronous lookup is a cache hit.
		assetProvider.GetAsset(innerDiscriminator, innerId).Should().NotBeNull();
		innerStorage.DidNotReceiveWithAnyArgs()
			.GetAssetJson(Arg.Any<IEnumerable<Guid>>());
	}


	[Fact]
	public async Task GetAssetAsync_TwoReferencesInSameStorage_ReadsJsonInOneBatch()
	{
		// Arrange
		var outerId = Guid.Parse("5b8c8a0e-1f9e-4f0e-8a5e-8f1c2a4a0b11");
		var firstId = Guid.Parse("c3d0e6f1-2a3b-4c5d-9e6f-7a8b9c0d1e2f");
		var secondId = Guid.Parse("9d4e2a71-6b8c-4f3d-a1e5-2c7b8f0d9a63");

		var outerJson = Encoding.UTF8.GetBytes(
			$$"""
			{
				"Id": "{{outerId}}",
				"First": { "$asset": "First", "Id": "{{firstId}}" },
				"Second": { "$asset": "Second", "Id": "{{secondId}}" }
			}
			"""
		);
		var firstJson = "{}"u8.ToArray();
		var secondJson = "{}"u8.ToArray();

		var jsons = new Dictionary<Guid, byte[]>
		{
			[outerId] = outerJson,
			[firstId] = firstJson,
			[secondId] = secondJson,
		};

		var assetStorage = Substitute.For<IAssetStorage>();
		assetStorage
			.GetAssetJsonAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
			.Returns(call => Task.FromResult(
				((IEnumerable<Guid>)call[0]!).ToDictionary(id => id, id => jsons[id])
			));

		var outerSerializer = Substitute.For<IAssetSerializer>();
		outerSerializer.Deserialize(outerJson).Returns(new Texture { Id = outerId });

		var firstSerializer = Substitute.For<IAssetSerializer>();
		firstSerializer.Deserialize(firstJson).Returns(new Texture { Id = firstId });

		var secondSerializer = Substitute.For<IAssetSerializer>();
		secondSerializer.Deserialize(secondJson).Returns(new Texture { Id = secondId });

		var serializerRegistry = Substitute.For<IAssetSerializerRegistry>();
		serializerRegistry.GetByDiscriminator("Outer").Returns(outerSerializer);
		serializerRegistry.GetByDiscriminator("First").Returns(firstSerializer);
		serializerRegistry.GetByDiscriminator("Second").Returns(secondSerializer);

		var assetProvider = new AssetProvider(
			RegistryWith(
				(outerId, assetStorage),
				(firstId, assetStorage),
				(secondId, assetStorage)
			),
			serializerRegistry
		);

		// Act
		var result = await assetProvider.GetAssetAsync("Outer", outerId);

		// Assert
		result.Should().NotBeNull();

		await assetStorage.Received(1).GetAssetJsonAsync(
			Arg.Is<IEnumerable<Guid>>(ids =>
				ids.Count() == 2 && ids.Contains(firstId) && ids.Contains(secondId)),
			Arg.Any<CancellationToken>());

		// Both references were preloaded, so these lookups are cache hits.
		assetProvider.GetAsset("First", firstId).Should().NotBeNull();
		assetProvider.GetAsset("Second", secondId).Should().NotBeNull();

		await assetStorage.Received(2).GetAssetJsonAsync(
			Arg.Any<IEnumerable<Guid>>(),
			Arg.Any<CancellationToken>());
	}


	private static AssetRegistry RegistryWith(
		params (Guid AssetId, IAssetStorage Storage)[] entries
	) =>
		new(entries.ToDictionary(x => x.AssetId, x => x.Storage));


	private static Dictionary<Guid, byte[]> JsonFor(CallInfo call, byte[] json) =>
		((IEnumerable<Guid>)call[0]!).ToDictionary(id => id, _ => json);
}
