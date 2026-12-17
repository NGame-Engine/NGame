using System.Text.Json;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Assets.JsonConverters;
using NGame.Assets.SerializerProxies;
using NGame.Assets.Storages;
using NSubstitute;

namespace NGame.Engine.Tests.Assets.JsonConverters;



[Collection("Setting IAssetJsonConverterImplementation")]
public class AssetJsonConverterTests
{
	private static void SetImplementation(
		IAssetJsonConverterImplementation converterImplementation
	)
	{
		var builder = Host.CreateApplicationBuilder();
		builder.Services.AddSingleton(converterImplementation);
		var app = builder.Build();
		app.UseAssets();
	}


	[Fact]
	public void Read_UsesImplementation()
	{
		// Arrange
		var assetJsonConverter = new AssetJsonConverter();

		var utf8JsonReader =
			new Utf8JsonReader(
				"""
				{
					"$asset":"TestAsset",
					"Id":"bbe022fb-3090-4153-9981-d166a5c4b0e8"
				}
				"""u8
			);

		var assetProvider = Substitute.For<IAssetProvider>();
		var testAsset = new TestAsset();
		assetProvider
			.GetAsset("TestAsset", Guid.Parse("bbe022fb-3090-4153-9981-d166a5c4b0e8"))
			.Returns(testAsset);

		var converterImplementation =
			new AssetJsonConverterImplementation(
				assetProvider,
				Substitute.For<IAssetSerializerRegistry>()
			);
		SetImplementation(converterImplementation);


		// Act
		var result = assetJsonConverter.Read(
			ref utf8JsonReader,
			typeof(TestAsset),
			JsonSerializerOptions.Default
		);

		// Assert
		result.Should().Be(testAsset);
	}


	[Fact]
	public void Write_UsesImplementation()
	{
		// Arrange
		var assetJsonConverter = new AssetJsonConverter();
		using var memoryStream = new MemoryStream();
		var utf8JsonWriter = new Utf8JsonWriter(memoryStream);
		var converterImplementation = Substitute.For<IAssetJsonConverterImplementation>();
		SetImplementation(converterImplementation);

		var asset = new TestAsset();


		// Act
		assetJsonConverter.Write(
			utf8JsonWriter,
			asset,
			JsonSerializerOptions.Default
		);

		// Assert
		converterImplementation.Received().Write(utf8JsonWriter, asset);
	}


	private class TestAsset : Asset;
}
