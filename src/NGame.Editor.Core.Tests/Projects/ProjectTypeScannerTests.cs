using AwesomeAssertions;
using NGame.Editor.Core.Projects;
using NGame.Engine;

[assembly: AssetDataExtension("EDTEST", "Test.SampleAsset")]

namespace NGame.Editor.Core.Tests.Projects;



public class ProjectTypeScannerTests
{
	[Fact]
	public void FindsAssetsComponentsAndScripts()
	{
		var types = ProjectTypeScanner.Scan([typeof(SampleComponent).Assembly]);

		types.AssetTypes.Should().Contain(x => x.Discriminator == "Test.SampleAsset");
		types.ComponentTypes.Should().Contain(x => x.Discriminator == "Test.SampleComponent");
		types.ComponentTypes.Should().NotContain(x => x.Type == typeof(NotAComponent));
	}


	[Fact]
	public void UsesTheEngineAttributesForNameAndDiscriminator()
	{
		var types = ProjectTypeScanner.Scan([typeof(SampleComponent).Assembly]);

		var component = types.FindComponentType("Test.SampleComponent")!;
		component.Name.Should().Be("Sample Component");
		component.Type.Should().Be(typeof(SampleComponent));

		types.FindAssetType("Test.SampleAsset")!.Name.Should().Be("Sample Asset");
	}


	[Fact]
	public void IncludesTheEnginesOwnTypes()
	{
		var types = ProjectTypeScanner.Scan([typeof(Transform).Assembly]);

		types.ComponentTypes.Should().Contain(x => x.Type == typeof(Transform));
		types.AssetTypes.Should().Contain(x => x.Type == typeof(Prefab));
	}


	[Fact]
	public void CollectsAssetDataExtensionsFromTypesAndAssemblies()
	{
		var types = ProjectTypeScanner.Scan([typeof(SampleComponent).Assembly]);

		types
			.FindAssetType("Test.SampleAsset")!
			.DataExtensions.Should()
			.Equal([".sample"]);

		types
			.FindAssetDiscriminatorForExtension(".SAMPLE")
			.Should()
			.Be("Test.SampleAsset");

		types
			.FindAssetDiscriminatorForExtension(".edtest")
			.Should()
			.Be("Test.SampleAsset");

		types.FindAssetDiscriminatorForExtension(".missing").Should().BeNull();
	}


	[Fact]
	public void FindsDefaultAssetDataExtensionsFromTheEngine()
	{
		var types = ProjectTypeScanner.Scan([typeof(Transform).Assembly]);

		types
			.FindAssetDiscriminatorForExtension(".png")
			.Should()
			.Be(BuiltInDiscriminators.Texture);

		types
			.FindAssetDiscriminatorForExtension(".ogg")
			.Should()
			.Be("NGame.Engine.AudioClip");
	}


	[Fact]
	public void RejectsDuplicateAssetDataExtensionDeclarations()
	{
		var act = () => ProjectTypeScanner.BuildAssetDataExtensionMap(
			[
				(".png", "First.Asset", "asset type 'First.Asset'"),
				("PNG", "Second.Asset", "asset type 'Second.Asset'"),
			]
		);

		act.Should()
			.Throw<InvalidOperationException>()
			.WithMessage("*'.png'*First.Asset*Second.Asset*");
	}
}
