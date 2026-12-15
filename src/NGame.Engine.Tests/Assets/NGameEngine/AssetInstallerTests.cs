using System.Text;
using System.Text.Json.Serialization;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Assets.Storages;

namespace NGame.Engine.Tests.Assets.NGameEngine;



public class AssetTypeExtensionsTests
{
	[Fact]
	public void UseAssetType_TestAsset_NoException()
	{
		// Arrange
		var builder = Host.CreateApplicationBuilder();
		builder
			.AddAssets()
			.AddJsonContext(DefaultAssetContext.Default);
		using var app = builder.Build();

		var jsonOptions =
			app.Services.GetRequiredService<INGameJsonSerializerOptions>();

		// Act
		app.UseAssetType(jsonOptions.GetAssetTypeInfo<TestAsset>());

		// Assert
	}


	[Fact]
	public void UseAssetType_TestAsset_GetsWorkingSerializer()
	{
		// Arrange
		var builder = Host.CreateApplicationBuilder();
		builder
			.AddAssets()
			.AddJsonContext(DefaultAssetContext.Default);
		using var app = builder.Build();

		var jsonOptions =
			app.Services.GetRequiredService<INGameJsonSerializerOptions>();

		app.UseAssetType(jsonOptions.GetAssetTypeInfo<TestAsset>());

		var assetSerializerRegistry =
			app.Services.GetRequiredService<IAssetSerializerRegistry>();

		var assetSerializer = assetSerializerRegistry.GetForType(typeof(TestAsset));

		var testAsset = new TestAsset
			{ Id = Guid.Parse("EB7F3566-C475-41BF-82BD-985698BD506B") };

		// Act
		var json = assetSerializer.Serialize(testAsset);
		var result =
			(TestAsset?)assetSerializer.Deserialize(Encoding.UTF8.GetBytes(json));


		// Assert
		result.Should().NotBeNull();
		result.Id.Should().Be(testAsset.Id);
	}


	public class TestAsset : Asset;
}



[JsonSerializable(typeof(AssetTypeExtensionsTests.TestAsset))]
internal partial class DefaultAssetContext : JsonSerializerContext;
