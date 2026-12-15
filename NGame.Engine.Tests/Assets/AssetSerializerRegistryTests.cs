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
		registry.Add(serializer, typeof(TestAsset));
		var result = registry.GetByDiscriminator("TestDiscriminator");

		// Assert
		result.Should().Be(serializer);
	}



	[Asset(Discriminator = "TestDiscriminator")]
	private class TestAsset : Asset;
}
