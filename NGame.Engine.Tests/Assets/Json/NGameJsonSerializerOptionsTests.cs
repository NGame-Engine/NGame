using System.Text.Json;
using System.Text.Json.Serialization;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Engine;

namespace NGame.Engine.Tests.Assets.Json;



[Collection("Setting IAssetJsonConverterImplementation")]
public class NGameJsonSerializerOptionsTests
{
	[Fact]
	public void ComponentOptions_AssetMember_IsWrittenAsReference()
	{
		// Arrange
		var builder = Host.CreateApplicationBuilder();
		builder
			.AddAssets()
			.AddJsonContext(ProfileContext.Default);
		using var app = builder.Build();
		app.UseAssets();

		var jsonOptions =
			app.Services.GetRequiredService<INGameJsonSerializerOptions>();

		app.UseAssetSerializers(
			new AssetTypeDescriptor[]
			{
				new(
					AssetSerializer.FromJsonTypeInfo(
						jsonOptions.GetAssetTypeInfo<ProfileAsset>()
					),
					typeof(ProfileAsset),
					AssetAttribute.GetDiscriminator(typeof(ProfileAsset)),
					AssetAttribute.GetName(typeof(ProfileAsset))
				)
			}
		);

		var id = Guid.NewGuid();
		var holder = new Holder { Asset = new ProfileAsset { Id = id } };

		// Act
		var json = JsonSerializer.Serialize(
			holder,
			jsonOptions.GetComponentTypeInfo<Holder>()
		);

		// Assert
		json.Should().Contain("$asset");
		json.Should().Contain(id.ToString());
	}


	[Fact]
	public void AssetOptions_Asset_IsWrittenAsFullObject()
	{
		// Arrange
		var builder = Host.CreateApplicationBuilder();
		builder
			.AddAssets()
			.AddJsonContext(ProfileContext.Default);
		using var app = builder.Build();
		app.UseAssets();

		var jsonOptions =
			app.Services.GetRequiredService<INGameJsonSerializerOptions>();

		var id = Guid.NewGuid();

		// Act
		var json = JsonSerializer.Serialize(
			new ProfileAsset { Id = id },
			jsonOptions.GetAssetTypeInfo<ProfileAsset>()
		);

		// Assert
		json.Should().NotContain("$asset");
		json.Should().Contain(id.ToString());
	}



	public class Holder
	{
		public ProfileAsset? Asset { get; set; }
	}


	public class ProfileAsset : Asset;
}



[JsonSerializable(typeof(NGameJsonSerializerOptionsTests.Holder))]
[JsonSerializable(typeof(NGameJsonSerializerOptionsTests.ProfileAsset))]
internal partial class ProfileContext : JsonSerializerContext;
