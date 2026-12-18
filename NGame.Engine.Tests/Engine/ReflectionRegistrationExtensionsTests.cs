using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Assets.Storages;
using NGame.Engine;
using NGame.Prefabs.Serializers;

namespace NGame.Engine.Tests.Engine;



[Collection("Setting IAssetJsonConverterImplementation")]
public class ReflectionRegistrationExtensionsTests
{
	[Fact]
	public void UseNGameTypesInThisAssembly_RegistersAsset()
	{
		// Arrange
		using var app = CreateHost();

		// Act
		app.UseNGameTypesInThisAssembly(
			typeof(ReflectionRegistrationExtensionsTests).Assembly
		);

		// Assert
		var registry = app.Services.GetRequiredService<IAssetSerializerRegistry>();

		registry.GetForType(typeof(ScanAsset)).Should().NotBeNull();
		registry.GetDiscriminator(typeof(ScanAsset)).Should().Be(ScanAsset.Discriminator);
	}


	[Fact]
	public void UseNGameTypesInThisAssembly_RegistersComponent()
	{
		// Arrange
		using var app = CreateHost();

		// Act
		app.UseNGameTypesInThisAssembly(
			typeof(ReflectionRegistrationExtensionsTests).Assembly
		);

		// Assert
		var collection = app.Services.GetRequiredService<IComponentSerializerCollection>();

		collection.GetSerializer(ScanComponent.Discriminator).Should().NotBeNull();
	}


	[Fact]
	public void UseNGameTypesInThisAssembly_RegistersScript()
	{
		// Arrange
		using var app = CreateHost();

		// Act
		app.UseNGameTypesInThisAssembly(
			typeof(ReflectionRegistrationExtensionsTests).Assembly
		);

		// Assert
		var collection = app.Services.GetRequiredService<IComponentSerializerCollection>();

		collection.GetSerializer(typeof(ScanScript).FullName!).Should().NotBeNull();
	}


	[Fact]
	public void UseAsset_RegistersAsset()
	{
		// Arrange
		using var app = CreateHost();

		// Act
		app.UseAsset<ScanAsset>();

		// Assert
		var registry = app.Services.GetRequiredService<IAssetSerializerRegistry>();

		registry.GetForType(typeof(ScanAsset)).Should().NotBeNull();
	}


	[Fact]
	public void UseNGameTypesInThisAssembly_CalledTwice_Throws()
	{
		// Arrange
		using var app = CreateHost();

		app.UseNGameTypesInThisAssembly(
			typeof(ReflectionRegistrationExtensionsTests).Assembly
		);

		// Act
		var act = () => app.UseNGameTypesInThisAssembly(
			typeof(ReflectionRegistrationExtensionsTests).Assembly
		);

		// Assert
		act.Should().Throw<InvalidOperationException>().WithMessage("*already registered*");
	}


	private static IHost CreateHost()
	{
		var builder = Host.CreateApplicationBuilder();
		builder.AddNGame();

		var app = builder.Build();
		app.UseNGame();

		return app;
	}
}



[Asset(Discriminator = ScanAsset.Discriminator)]
internal class ScanAsset : Asset
{
	public const string Discriminator = "ReflectionRegistration.ScanAsset";
}



[Component(Discriminator = ScanComponent.Discriminator)]
internal struct ScanComponent
{
	public const string Discriminator = "ReflectionRegistration.ScanComponent";

	public int Value { get; set; }
}



internal class ScanScript : Script;
