using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace NGame.Engine.Tests.Engine;



[Collection("Setting IAssetJsonConverterImplementation")]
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
					ValidateScopes = true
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
}
