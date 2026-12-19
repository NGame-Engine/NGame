using AwesomeAssertions;
using NGame.Editor.Core.Projects;
using NGame.Engine;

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
}
