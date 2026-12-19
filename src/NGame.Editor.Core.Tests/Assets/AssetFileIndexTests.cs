using AwesomeAssertions;
using NGame.Editor.Core.Assets;

namespace NGame.Editor.Core.Tests.Assets;



public class AssetFileIndexTests
{
	[Fact]
	public void ReadsIdAndDiscriminatorOfSidecars()
	{
		using var project = new TempProject();
		var path = project.Write(
			"Scene.ng.json",
			"""
			{ "$asset": "NGame.Engine.Prefab", "Id": "9887B030-0E28-48CD-B84C-D4887951D088" }
			"""
		);

		var index = new AssetFileIndex(project.Root);
		index.Refresh();

		var file = index.Files.Should().ContainSingle().Subject;
		file.FilePath.Should().Be(path);
		file.Discriminator.Should().Be("NGame.Engine.Prefab");
		file.Id.Should().Be(Guid.Parse("9887B030-0E28-48CD-B84C-D4887951D088"));
		file.DataFilePath.Should().BeNull();
	}


	[Fact]
	public void FindsTheDataFileOfASidecar()
	{
		using var project = new TempProject();
		project.Write("sheet.png", "not really a png");
		project.Write(
			"sheet.png.ng.json",
			"""{ "$asset": "NGame.Engine.Texture", "Id": "7eff9524-d478-407a-bff7-7c87551963f1" }"""
		);

		var index = new AssetFileIndex(project.Root);
		index.Refresh();

		var file = index.Files.Should().ContainSingle().Subject;
		file.DataFilePath.Should().Be(Path.Combine(project.Root, "sheet.png"));
		file.Name.Should().Be("sheet.png");
	}


	[Fact]
	public void IgnoresBuildOutput()
	{
		using var project = new TempProject();
		project.Write(
			"Scene.ng.json",
			"""{ "$asset": "NGame.Engine.Prefab", "Id": "9887B030-0E28-48CD-B84C-D4887951D088" }"""
		);
		project.Write(
			"bin/Debug/Scene.ng.json",
			"""{ "$asset": "NGame.Engine.Prefab", "Id": "11111111-1111-1111-1111-111111111111" }"""
		);
		project.Write(
			"obj/_assetpacks/Scene.ng.json",
			"""{ "$asset": "NGame.Engine.Prefab", "Id": "22222222-2222-2222-2222-222222222222" }"""
		);

		var index = new AssetFileIndex(project.Root);
		index.Refresh();

		index.Files.Should().ContainSingle();
	}


	[Fact]
	public void SkipsFilesWithoutAnAssetDiscriminator()
	{
		using var project = new TempProject();
		project.Write("Broken.ng.json", """{ "Id": "9887B030-0E28-48CD-B84C-D4887951D088" }""");
		project.Write("NotJson.ng.json", "this is not json");

		var index = new AssetFileIndex(project.Root);
		index.Refresh();

		index.Files.Should().BeEmpty();
	}


	[Fact]
	public void ResolvesAssetsByIdAndDiscriminator()
	{
		using var project = new TempProject();
		project.Write(
			"One.ng.json",
			"""{ "$asset": "Test.SampleAsset", "Id": "11111111-1111-1111-1111-111111111111" }"""
		);
		project.Write(
			"Two.ng.json",
			"""{ "$asset": "Test.SampleAsset", "Id": "22222222-2222-2222-2222-222222222222" }"""
		);
		project.Write(
			"Three.ng.json",
			"""{ "$asset": "NGame.Engine.Prefab", "Id": "33333333-3333-3333-3333-333333333333" }"""
		);

		var index = new AssetFileIndex(project.Root);
		index.Refresh();

		index.TryGetById(Guid.Parse("22222222-2222-2222-2222-222222222222"))!
			.Name.Should().Be("Two");
		index.GetByDiscriminator("Test.SampleAsset").Should().HaveCount(2);
		index.TryGetById(Guid.NewGuid()).Should().BeNull();
	}
}
