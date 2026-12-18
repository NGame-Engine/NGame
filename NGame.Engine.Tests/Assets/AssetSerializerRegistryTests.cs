using AwesomeAssertions;
using NGame.Assets;
using NGame.Assets.Storages;
using NSubstitute;

namespace NGame.Engine.Tests.Assets;



public class AssetSerializerRegistryTests
{
	[Fact]
	public void GetByDiscriminator_UnknownDiscriminator_ThrowsDescriptiveException()
	{
		// Arrange
		var registry = new AssetSerializerRegistry();

		// Act
		var act = () => registry.GetByDiscriminator("Unknown");

		// Assert
		act
			.Should()
			.Throw<InvalidOperationException>()
			.WithMessage("*'Unknown'*");
	}


	[Fact]
	public void GetForType_UnknownType_ThrowsDescriptiveException()
	{
		// Arrange
		var registry = new AssetSerializerRegistry();

		// Act
		var act = () => registry.GetForType(typeof(TestAsset));

		// Assert
		act
			.Should()
			.Throw<InvalidOperationException>()
			.WithMessage($"*'{typeof(TestAsset).FullName}'*");
	}


	[Fact]
	public void GetByDiscriminator_RegisteredSerializer_ReturnsSerializer()
	{
		// Arrange
		var registry = new AssetSerializerRegistry();
		var serializer = Substitute.For<IAssetSerializer>();

		// Act
		registry.Add(CreateTestDescriptor(serializer));
		var result = registry.GetByDiscriminator("TestDiscriminator");

		// Assert
		result.Should().Be(serializer);
	}


	[Fact]
	public void GetForType_RegisteredType_ReturnsSerializer()
	{
		// Arrange
		var registry = new AssetSerializerRegistry();
		var serializer = Substitute.For<IAssetSerializer>();

		// Act
		registry.Add(CreateTestDescriptor(serializer));
		var result = registry.GetForType(typeof(TestAsset));

		// Assert
		result.Should().Be(serializer);
	}


	[Fact]
	public void GetDiscriminator_RegisteredType_ReturnsRegisteredDiscriminator()
	{
		// Arrange
		var registry = new AssetSerializerRegistry();
		registry.Add(CreateTestDescriptor(Substitute.For<IAssetSerializer>()));

		// Act
		var result = registry.GetDiscriminator(typeof(TestAsset));

		// Assert
		result.Should().Be("TestDiscriminator");
	}


	[Fact]
	public void Add_DuplicateDiscriminator_ThrowsAndNamesBothTypes()
	{
		// Arrange
		var registry = new AssetSerializerRegistry();
		registry.Add(CreateTestDescriptor(Substitute.For<IAssetSerializer>()));

		// Act
		var act = () => registry.Add(
			new AssetTypeDescriptor(
				Substitute.For<IAssetSerializer>(),
				typeof(OtherTestAsset),
				"TestDiscriminator",
				"Other Test Asset"
			)
		);

		// Assert
		act
			.Should()
			.Throw<InvalidOperationException>()
			.WithMessage(
				$"*'{typeof(TestAsset).FullName}'*'{typeof(OtherTestAsset).FullName}'*"
			);
	}


	[Fact]
	public void Add_TypeAlreadyRegistered_ThrowsAndNamesBothDiscriminators()
	{
		// Arrange
		var registry = new AssetSerializerRegistry();
		registry.Add(CreateTestDescriptor(Substitute.For<IAssetSerializer>()));

		// Act
		var act = () => registry.Add(
			new AssetTypeDescriptor(
				Substitute.For<IAssetSerializer>(),
				typeof(TestAsset),
				"OtherDiscriminator",
				"Test Asset"
			)
		);

		// Assert
		act
			.Should()
			.Throw<InvalidOperationException>()
			.WithMessage(
				$"*'{typeof(TestAsset).FullName}'*'TestDiscriminator'*'OtherDiscriminator'*"
			);
	}


	private static AssetTypeDescriptor CreateTestDescriptor(IAssetSerializer serializer) =>
		new(serializer, typeof(TestAsset), "TestDiscriminator", "Test Asset");


	private class TestAsset : Asset;
	private class OtherTestAsset : Asset;
}
