using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets.JsonConverters;

namespace NGame.Engine.Tests.Engine;



public class NGameInstallerTests
{
	[Fact]
	public void AddNGame_ServiceProviderValidation_IsSuccessful()
	{
		// Arrange
		var builder = Host.CreateApplicationBuilder();
		builder.AddNGame();

		// Act
		using var serviceProvider =
			builder.Services.BuildServiceProvider(
				new ServiceProviderOptions
				{
					ValidateOnBuild = true,
					ValidateScopes = true,
				}
			);

		// Assert
		serviceProvider.Should().NotBeNull();
	}


	[Fact]
	public void UseNGame_BuildHost_IsSuccessful()
	{
		// Arrange
		var builder = Host.CreateApplicationBuilder();
		builder.AddNGame();

		// Act
		using var app = builder.Build();
		app.UseNGame();

		// Assert
		app.Should().NotBeNull();
	}


	[Fact]
	public void UseNGame_ExcludesPrefabFromAssetReferences()
	{
		// Arrange
		var builder = Host.CreateApplicationBuilder();
		builder.AddNGame();
		using var app = builder.Build();

		// Act
		app.UseNGame();

		// Assert
		var assetJsonConverter =
			app.Services.GetRequiredService<AssetJsonConverter>();

		assetJsonConverter.CanConvert(typeof(Prefab)).Should().BeFalse();
	}
}
