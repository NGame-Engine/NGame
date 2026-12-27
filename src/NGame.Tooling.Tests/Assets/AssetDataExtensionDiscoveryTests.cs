using AwesomeAssertions;
using NGame.Engine;
using NGame.Tooling;

[assembly: AssetDataExtension("FIXTURE-SVG", "Test.FixtureTexture")]

namespace NGame.Tooling.Tests.Assets;



public class AssetDataExtensionDiscoveryTests : IDisposable
{
	private readonly string _root = Path.Combine(
		Path.GetTempPath(),
		$"ngame-asset-extensions-{Guid.NewGuid():N}"
	);


	public AssetDataExtensionDiscoveryTests()
	{
		Directory.CreateDirectory(_root);
	}


	public void Dispose()
	{
		if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
	}


	[Fact]
	public void DiscoversExtensionsFromTypesAndAssemblyAttributes()
	{
		var entries = AssetDataExtensionDiscovery.Discover(
			typeof(AssetDataExtensionDiscoveryTests).Assembly.Location,
			[]
		);

		entries
			.Should()
			.Contain(new AssetDataExtensionEntry(".fixture", "Test.FixtureTexture"));
		entries
			.Should()
			.Contain(new AssetDataExtensionEntry(".fixture2", "Test.FixtureTexture"));
		entries
			.Should()
			.Contain(new AssetDataExtensionEntry(".fixture-svg", "Test.FixtureTexture"));
	}


	[Fact]
	public void UsesTheFullTypeNameWhenNoDiscriminatorIsSet()
	{
		var entries = AssetDataExtensionDiscovery.Discover(
			typeof(AssetDataExtensionDiscoveryTests).Assembly.Location,
			[]
		);

		entries
			.Should()
			.Contain(new AssetDataExtensionEntry(
				".fixture-implicit",
				"NGame.Tooling.Tests.Assets.AssetDataExtensionDiscoveryTests+FixtureImplicitAsset"
			));
	}


	[Fact]
	public void DiscoversExtensionsFromReferencedAssemblies()
	{
		var entries = AssetDataExtensionDiscovery.Discover(
			typeof(Texture).Assembly.Location,
			[typeof(AssetDataExtensionDiscoveryTests).Assembly.Location]
		);

		entries
			.Should()
			.Contain(new AssetDataExtensionEntry(
				".png",
				BuiltInDiscriminators.Texture
			));
		entries
			.Should()
			.Contain(new AssetDataExtensionEntry(".wav", "NGame.Engine.AudioClip"));
		entries
			.Should()
			.Contain(new AssetDataExtensionEntry(".fixture", "Test.FixtureTexture"));
	}


	[Fact]
	public void RejectsDuplicateExtensionDeclarations()
	{
		var act = () => AssetDataExtensionDiscovery.BuildMap(
			[
				new AssetDataExtensionDeclaration("PNG", "First.Asset", "type First.Asset"),
				new AssetDataExtensionDeclaration(".png", "Second.Asset", "type Second.Asset"),
			]
		);

		act.Should()
			.Throw<InvalidOperationException>()
			.WithMessage("*'.png'*type First.Asset*type Second.Asset*");
	}


	[Fact]
	public void WritesAndReadsTheExtensionList()
	{
		var path = Path.Combine(_root, "extensions.txt");
		var entries = new[]
		{
			new AssetDataExtensionEntry(".png", BuiltInDiscriminators.Texture),
			new AssetDataExtensionEntry(".wav", "NGame.Engine.AudioClip"),
		};

		AssetDataExtensionList.WriteToFile(path, entries);

		AssetDataExtensionList.ReadFromFile(path).Should().Equal(entries);
	}


	[Asset(
		Discriminator = "Test.FixtureTexture",
		DataExtensions = ["FIXTURE", ".Fixture2"]
	)]
	public class FixtureTexture : Asset;



	[Asset(DataExtensions = [".fixture-implicit"])]
	public class FixtureImplicitAsset : Asset;
}
