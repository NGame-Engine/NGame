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
			.Contain(x => x.Extension == ".fixture" && x.Discriminator == "Test.FixtureTexture");
		entries
			.Should()
			.Contain(x => x.Extension == ".fixture2" && x.Discriminator == "Test.FixtureTexture");
		entries
			.Should()
			.Contain(x => x.Extension == ".fixture-svg" && x.Discriminator == "Test.FixtureTexture");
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
			.Contain(x =>
				x.Extension == ".fixture-implicit" &&
				x.Discriminator ==
				"NGame.Tooling.Tests.Assets.AssetDataExtensionDiscoveryTests+FixtureImplicitAsset"
			);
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
			.Contain(x =>
				x.Extension == ".png" &&
				x.Discriminator == BuiltInDiscriminators.Texture
			);
		entries
			.Should()
			.Contain(x =>
				x.Extension == ".ogg" &&
				x.Discriminator == "NGame.Engine.AudioClip"
			);
		entries
			.Should()
			.Contain(x => x.Extension == ".fixture" && x.Discriminator == "Test.FixtureTexture");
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
	public void MergesSharedTransitiveDeclarationsWithoutError()
	{
		var firstPath = Path.Combine(_root, "first.txt");
		var secondPath = Path.Combine(_root, "second.txt");
		var shared = new AssetDataExtensionEntry(
			".png",
			BuiltInDiscriminators.Texture
		)
		{
			Owner = "asset type 'NGame.Engine.Texture' in assembly 'NGame.Engine'",
		};
		var own = new AssetDataExtensionEntry(".font", "Test.Font")
		{
			Owner = "asset type 'Test.Font' in assembly 'Test'",
		};

		AssetDataExtensionList.WriteToFile(firstPath, [shared]);
		AssetDataExtensionList.WriteToFile(secondPath, [shared, own]);

		var merged = AssetDataExtensionList.MergeFromFiles([firstPath, secondPath]);

		merged.Should().Equal([own, shared]);
	}


	[Fact]
	public void RejectsConflictingTransitiveDeclarations()
	{
		var firstPath = Path.Combine(_root, "first.txt");
		var secondPath = Path.Combine(_root, "second.txt");
		AssetDataExtensionList.WriteToFile(
			firstPath,
			[
				new AssetDataExtensionEntry(".png", "First.Texture")
				{
					Owner = "type 'First.Texture' in assembly 'First'",
				},
			]
		);
		AssetDataExtensionList.WriteToFile(
			secondPath,
			[
				new AssetDataExtensionEntry(".png", "Second.Texture")
				{
					Owner = "type 'Second.Texture' in assembly 'Second'",
				},
			]
		);

		var act = () => AssetDataExtensionList.MergeFromFiles([firstPath, secondPath]);

		act.Should()
			.Throw<InvalidOperationException>()
			.WithMessage("*'.png'*First.Texture*Second.Texture*");
	}


	[Fact]
	public void WritesAndReadsTheExtensionList()
	{
		var path = Path.Combine(_root, "extensions.txt");
		var entries = new[]
		{
			new AssetDataExtensionEntry(".png", BuiltInDiscriminators.Texture),
			new AssetDataExtensionEntry(".ogg", "NGame.Engine.AudioClip"),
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
