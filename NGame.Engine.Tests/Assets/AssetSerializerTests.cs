using System.Text;
using System.Text.Json.Serialization;
using AwesomeAssertions;
using NGame.Assets;
using NGame.Engine;

namespace NGame.Engine.Tests.Assets;


public class AssetSerializerTests
{
	[Fact]
	public void FromType_Serialize_Deserialize_RoundTrips()
	{
		// Arrange
		var asset = new TestAsset
		{
			Id = Guid.Parse("EB7F3566-C475-41BF-82BD-985698BD506B"),
			Value = 42
		};

		var serializer = AssetSerializer.FromType(typeof(TestAsset));


		// Act
		var json = serializer.Serialize(asset);
		var result = (TestAsset?)serializer.Deserialize(Encoding.UTF8.GetBytes(json));


		// Assert
		result.Should().NotBeNull();
		result!.Id.Should().Be(asset.Id);
		result.Value.Should().Be(42);
	}


	[Fact]
	public void FromJsonTypeInfo_Serialize_Deserialize_RoundTrips()
	{
		// Arrange
		var asset = new TestAsset
		{
			Id = Guid.Parse("EB7F3566-C475-41BF-82BD-985698BD506B"),
			Value = 42
		};

		var serializer = AssetSerializer.FromJsonTypeInfo(AssetSerializerDefaultContext.Default.TestAsset);


		// Act
		var json = serializer.Serialize(asset);
		var result = (TestAsset?)serializer.Deserialize(Encoding.UTF8.GetBytes(json));


		// Assert
		result.Should().NotBeNull();
		result!.Id.Should().Be(asset.Id);
		result.Value.Should().Be(42);
	}


	[Fact]
	public void Serialize_WrongType_ThrowsArgumentException()
	{
		// Arrange
		var serializer = AssetSerializer.FromType(typeof(TestAsset));


		// Act
		var act = () => serializer.Serialize(new OtherTestAsset());


		// Assert
		act
			.Should()
			.Throw<ArgumentException>()
			.WithMessage("*Expected asset of type*")
			.And.ParamName.Should().Be("asset");
	}


	private class OtherTestAsset : Asset;


	public class TestAsset : Asset
	{
		public int Value { get; set; }
	}
}


[JsonSerializable(typeof(AssetSerializerTests.TestAsset))]
internal partial class AssetSerializerDefaultContext : JsonSerializerContext;
