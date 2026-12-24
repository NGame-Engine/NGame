using System.Text.Json.Nodes;
using AwesomeAssertions;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Prefabs;
using NGame.Editor.Core.Preview;
using NGame.Editor.Core.Projects;
using NGame.Engine;

namespace NGame.Editor.Core.Tests.Preview;



public class ScenePreviewBuilderTests
{
	private static readonly Guid TextureId = Guid.Parse("7eff9524-d478-407a-bff7-7c87551963f1");
	private static readonly Guid AtlasId = Guid.Parse("e593f538-90a5-4d45-bd05-f5ff23c96b38");

	private static readonly ProjectTypes Types = ProjectTypeScanner.Scan(
		[typeof(SampleComponent).Assembly, typeof(Transform).Assembly]
	);


	[Fact]
	public void PlacesASpriteAtItsTransform()
	{
		using var project = new TempProject();
		var document = CreateScene(project);
		var builder = CreateBuilder(project);

		var preview = builder.Build(document);

		var sprite = preview.Sprites.Should().ContainSingle().Subject;
		sprite.TextureFilePath.Should().Be(Path.Combine(project.Root, "sheet.png"));
		sprite.Left.Should().BeApproximately(0.5f, 0.0001f);
		sprite.Right.Should().BeApproximately(1.5f, 0.0001f);
		sprite.Bottom.Should().BeApproximately(1.5f, 0.0001f);
		sprite.Top.Should().BeApproximately(2.5f, 0.0001f);
		sprite.UvWidth.Should().Be(64);
		sprite.UvHeight.Should().Be(64);
	}


	[Fact]
	public void UsesTheCameraOfTheScene()
	{
		using var project = new TempProject();
		var document = CreateScene(project);
		var builder = CreateBuilder(project);

		var preview = builder.Build(document);

		preview.CenterX.Should().BeApproximately(3f, 0.0001f);
		preview.CenterY.Should().BeApproximately(4f, 0.0001f);
		preview.ViewWidth.Should().Be(20f);
	}


	[Fact]
	public void UsesTheSpriteColor()
	{
		using var project = new TempProject();
		var document = CreateScene(project);
		var sprite = document.Entities
			.Single(x => x.Name == "Sprite")
			.Components
			.Single(x => x.Discriminator == "NGame.Engine.SpriteRenderer");
		sprite.Node["Color"] = "#11223344";
		var builder = CreateBuilder(project);

		var preview = builder.Build(document);

		preview.Sprites.Should().ContainSingle().Subject.Color
			.Should().Be(new PreviewColor(0x11, 0x22, 0x33, 0x44));
	}


	[Fact]
	public void InheritsTheParentTransform()
	{
		using var project = new TempProject();
		var document = CreateScene(project);
		var builder = CreateBuilder(project);

		var parent = document.AddEntity(null, "Parent");
		TransformOf(parent).Node["Position"] = "10;0;0";

		var child = parent.AddChild("Child");
		TransformOf(child).Node["Position"] = "1;2;0";
		child.AddComponent("NGame.Engine.SpriteRenderer")
			.Node["TextureAtlas"] = new JsonObject
			{
				["$asset"] = "NGame.Engine.TextureAtlas",
				["Id"] = AtlasId.ToString(),
			};
		child.Components
			.Single(x => x.Discriminator == "NGame.Engine.SpriteRenderer")
			.Node["SpriteName"] = "all";

		var preview = builder.Build(document);

		preview.Sprites.Should().HaveCount(2);
		preview.Sprites[1].Left.Should().BeApproximately(10.5f, 0.0001f);
		preview.Sprites[1].Bottom.Should().BeApproximately(1.5f, 0.0001f);
	}


	private static PrefabComponent TransformOf(PrefabEntity entity) =>
		entity.Components.Single(x => x.Discriminator == "NGame.Engine.Transform");


	private static ScenePreviewBuilder CreateBuilder(TempProject project)
	{
		project.Write("sheet.png", "not really a png");
		project.Write(
			"sheet.png.ng.json",
			$$"""{ "$asset": "NGame.Engine.Texture", "Id": "{{TextureId}}" }"""
		);
		project.Write(
			"atlas.ng.json",
			$$"""
			{
			  "$asset": "NGame.Engine.TextureAtlas",
			  "Id": "{{AtlasId}}",
			  "Texture": { "$asset": "NGame.Engine.Texture", "Id": "{{TextureId}}" },
			  "Sprites": [ { "Name": "all", "Bounds": "0;0;64;64" } ]
			}
			"""
		);

		var index = new AssetFileIndex(project.Root);
		index.Refresh();

		return new ScenePreviewBuilder(index, Types, TestEngine.JsonOptions);
	}


	private static PrefabDocument CreateScene(TempProject project)
	{
		var path = project.Write(
			"Scene.ng.json",
			$$"""
			{
			  "$asset": "NGame.Engine.Prefab",
			  "Id": "9887B030-0E28-48CD-B84C-D4887951D088",
			  "Name": "Test Scene",
			  "Children": [
			    {
			      "Id": "19EE72AC-68AD-491E-B40A-BDA3E2287168",
			      "Name": "Camera",
			      "Components": [
			        { "$type": "NGame.Engine.Transform", "Position": "3;4;0" },
			        { "$type": "NGame.Engine.Camera", "OrthographicSize": 20 }
			      ]
			    },
			    {
			      "Id": "2B21BB47-C16A-4B4A-B125-C3DF7DC48CF0",
			      "Name": "Sprite",
			      "Components": [
			        { "$type": "NGame.Engine.Transform", "Position": "1;2;0" },
			        {
			          "$type": "NGame.Engine.SpriteRenderer",
			          "TextureAtlas": { "$asset": "NGame.Engine.TextureAtlas", "Id": "{{AtlasId}}" },
			          "SpriteName": "all"
			        }
			      ]
			    }
			  ]
			}
			"""
		);

		var types = Types;

		var file = new AssetFile(path, Guid.NewGuid(), "NGame.Engine.Prefab", null);
		var document = AssetDocument.Open(file).Value;

		return new PrefabDocument(document, types, TestEngine.JsonOptions);
	}
}
