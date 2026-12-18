using System.Text.Json;
using AwesomeAssertions;
using NGame.Assets;
using NGame.Assets.JsonConverters;
using NGame.Assets.Storages;
using NSubstitute;

namespace NGame.Engine.Tests.Assets.JsonConverters;



public class AssetJsonConverterTests
{
	[Fact]
	public void Read_UsesAssetProvider()
	{
		// Arrange
		var assetProvider = Substitute.For<IAssetProvider>();
		var testAsset = new TestAsset();
		assetProvider
			.GetAsset("TestAsset", Guid.Parse("bbe022fb-3090-4153-9981-d166a5c4b0e8"))
			.Returns(testAsset);

		var converter = CreateConverter(assetProvider);

		var utf8JsonReader =
			new Utf8JsonReader(
				"""
				{
					"$asset":"TestAsset",
					"Id":"bbe022fb-3090-4153-9981-d166a5c4b0e8"
				}
				"""u8
			);


		// Act
		var result = converter.Read(
			ref utf8JsonReader,
			typeof(TestAsset),
			JsonSerializerOptions.Default
		);


		// Assert
		result.Should().Be(testAsset);
	}


	[Fact]
	public void Write_WritesReferenceObject()
	{
		// Arrange
		var id = Guid.Parse("ebef957a-4d70-49d2-b323-0b84a06b4d09");
		var asset = new TestAsset { Id = id };

		var assetSerializerRegistry = Substitute.For<IAssetSerializerRegistry>();
		assetSerializerRegistry
			.GetDiscriminator(typeof(TestAsset))
			.Returns("NGame.Engine.Tests.TestAsset");

		var converter = CreateConverter(assetSerializerRegistry: assetSerializerRegistry);

		using var memoryStream = new MemoryStream();
		using var writer = new Utf8JsonWriter(memoryStream);


		// Act
		converter.Write(writer, asset, JsonSerializerOptions.Default);
		writer.Flush();


		// Assert
		memoryStream.Position = 0;
		using var reader = new StreamReader(memoryStream);

		reader.ReadToEnd().Should().Be(
			"{" +
			"\"$asset\":\"NGame.Engine.Tests.TestAsset\"," +
			"\"Id\":\"ebef957a-4d70-49d2-b323-0b84a06b4d09\"" +
			"}"
		);
	}


	[Fact]
	public void CanConvert_AssetType_ReturnsTrue()
	{
		// Arrange
		var converter = CreateConverter();

		// Act
		var canConvert = converter.CanConvert(typeof(TestAsset));

		// Assert
		canConvert.Should().BeTrue();
	}


	[Fact]
	public void CanConvert_IgnoredType_ReturnsFalse()
	{
		// Arrange
		var converter = CreateConverter();
		converter.AddTypeToIgnore(typeof(Prefab));

		// Act
		var canConvert = converter.CanConvert(typeof(Prefab));

		// Assert
		canConvert.Should().BeFalse();
	}


	private static AssetJsonConverter CreateConverter(
		IAssetProvider? assetProvider = null,
		IAssetSerializerRegistry? assetSerializerRegistry = null
	) =>
		new(
			assetProvider ?? Substitute.For<IAssetProvider>(),
			assetSerializerRegistry ?? Substitute.For<IAssetSerializerRegistry>()
		);



	private class TestAsset : Asset;
}
