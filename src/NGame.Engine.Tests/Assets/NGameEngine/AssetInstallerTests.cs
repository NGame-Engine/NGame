using System.Text.Json.Serialization;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets.Storages;

namespace NGame.Engine.Tests.Assets.NGameEngine;



public class AssetInstallerTests
{
	[Fact]
	public void UseAssetType_TestAsset_NoException()
	{
		// Arrange
		var builder = Host.CreateApplicationBuilder();
		builder.AddAssets();
		using var app = builder.Build();


		// Act
		app.UseAssetType(DefaultAssetContext.Default.TestAsset);


		// Assert
	}


	[Fact]
	public void UseAssetType_TestAsset_GetsWorkingSerializer()
	{
		// Arrange
		var builder = Host.CreateApplicationBuilder();
		builder.AddAssets();
		using var app = builder.Build();
		app.UseAssetType(DefaultAssetContext.Default.TestAsset);

		var assetSerializerRegistry =
			app.Services.GetRequiredService<IAssetSerializerRegistry>();

		var assetSerializer = assetSerializerRegistry.GetForType(typeof(TestAsset));

		var testAsset = new TestAsset
			{ Id = Guid.Parse("EB7F3566-C475-41BF-82BD-985698BD506B") };

		// Act
		var json = assetSerializer.Serialize(testAsset);
		var result = (TestAsset?)assetSerializer.Deserialize(json);


		// Assert
		result.Should().NotBeNull();
		result.Id.Should().Be(testAsset.Id);
	}


	public class TestAsset : Asset;
}



[JsonSerializable(typeof(AssetInstallerTests.TestAsset))]
internal partial class DefaultAssetContext : JsonSerializerContext;
