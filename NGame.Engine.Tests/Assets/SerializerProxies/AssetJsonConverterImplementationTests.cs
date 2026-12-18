using System.Text.Json;
using System.Text.Json.Serialization;
using AwesomeAssertions;
using NGame.Assets;
using NGame.Assets.SerializerProxies;
using NGame.Assets.Storages;
using NSubstitute;

namespace NGame.Engine.Tests.Assets.SerializerProxies;



public class AssetJsonConverterImplementationTests
{
	[Fact]
	public void Serialize_Value_WritesReferenceObject()
	{
		// Arrange
		var id = Guid.Parse("ebef957a-4d70-49d2-b323-0b84a06b4d09");
		var asset = new AssetSubType { Id = id, MyValue = 42 };

		var assetProvider = Substitute.For<IAssetProvider>();
		var assetSerializerRegistry = Substitute.For<IAssetSerializerRegistry>();
		assetSerializerRegistry
			.GetDiscriminator(typeof(AssetSubType))
			.Returns("NGame.Engine.AssetSubType");
		var adapterImplementation =
			new AssetJsonConverterImplementation(assetProvider, assetSerializerRegistry);

		using var memoryStream = new MemoryStream();
		using var writer = new Utf8JsonWriter(memoryStream);


		// Act
		adapterImplementation.Write(writer, asset);
		writer.Flush();


		// Assert
		memoryStream.Position = 0;
		using var reader = new StreamReader(memoryStream);
		var json = reader.ReadToEnd();

		json.Should().Be(
			"{" +
			"\"$asset\":\"NGame.Engine.AssetSubType\"," +
			"\"Id\":\"ebef957a-4d70-49d2-b323-0b84a06b4d09\"" +
			"}"
		);
	}


	[Fact]
	public void Deserialize_Value_FindsDiscriminator()
	{
		// Arrange
		var discriminator = "NGame.Engine.AssetSubType";
		var id = Guid.Parse("ebef957a-4d70-49d2-b323-0b84a06b4d09");
		var assetSubTypeInstance = new AssetSubType();

		var json =
			$$"""
			  {
			  	"SubTypeObject":{
			             "$asset": "{{discriminator}}",
			             "Id": "{{id}}"
			           }
			  }
			  """;


		var assetProvider = Substitute.For<IAssetProvider>();
		assetProvider
			.GetAsset(discriminator, id)
			.Returns(assetSubTypeInstance);

		var adapterImplementation =
			new AssetJsonConverterImplementation(
				assetProvider,
				Substitute.For<IAssetSerializerRegistry>()
			);

		var options = new JsonSerializerOptions
		{
			Converters = { new TestAssetJsonConverter(adapterImplementation) }
		};


		// Act
		var result = JsonSerializer.Deserialize<ThingWithAsset>(json, options);


		// Assert
		result.Should().NotBeNull();
		result.SubTypeObject.Should().Be(assetSubTypeInstance);
	}



	[Asset(Discriminator = "NGame.Engine.AssetSubType")]
	public class AssetSubType : Asset
	{
		public int MyValue { get; set; }
	}



	public class ThingWithAsset
	{
		public AssetSubType? SubTypeObject { get; set; }
	}



	private class TestAssetJsonConverter(
		IAssetJsonConverterImplementation implementation
	) : JsonConverter<Asset>
	{
		public override bool CanConvert(Type typeToConvert) =>
			typeToConvert.IsAssignableTo(typeof(Asset)) &&
			!typeToConvert.IsAssignableTo(typeof(Prefab));


		public override Asset? Read(
			ref Utf8JsonReader reader,
			Type typeToConvert,
			JsonSerializerOptions options
		) => implementation.Read(ref reader);


		public override void Write(
			Utf8JsonWriter writer,
			Asset value,
			JsonSerializerOptions options
		) => implementation.Write(writer, value);
	}
}
