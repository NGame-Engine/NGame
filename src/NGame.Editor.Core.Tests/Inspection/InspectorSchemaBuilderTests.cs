using System.Text.Json.Nodes;
using AwesomeAssertions;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Inspection;
using NGame.Editor.Core.Prefabs;
using NGame.Editor.Core.Projects;
using NGame.Engine;

namespace NGame.Editor.Core.Tests.Inspection;



public class InspectorSchemaBuilderTests
{
	private static readonly Guid AssetId = Guid.Parse("11111111-1111-1111-1111-111111111111");


	[Fact]
	public void BuildsAnEditorPerEditableProperty()
	{
		using var project = new TempProject();
		var (builder, document) = CreateBuilder(project);

		var component = document.Entities[0].AddComponent("Test.SampleComponent");
		var element = builder.BuildComponent(component, () => { });

		element.Kind.Should().Be(EditorElementKind.Group);
		element.Children.Select(x => x.Label).Should()
			.BeEquivalentTo(["Position", "Enabled", "Asset", "Numbers"]);
	}


	[Fact]
	public void BuildsAVector3AsItsOwnElement()
	{
		using var project = new TempProject();
		var (builder, document) = CreateBuilder(project);

		var component = document.Entities[0].AddComponent("Test.SampleComponent");
		component.Node["Position"] = "5;-3;0";
		var element = builder.BuildComponent(component, () => { });
		var position = element.Children.Single(x => x.Label == "Position");

		position.Kind.Should().Be(EditorElementKind.Vector3);
		position.Value.Should().Be("5;-3;0");
	}


	[Fact]
	public void BuildsVector2AndVector4AsTheirOwnElements()
	{
		using var project = new TempProject();
		var (builder, document) = CreateBuilder(project);

		var component = document.Entities[0].AddComponent("Test.VectorComponent");
		component.Node["Offset"] = "1;2";
		component.Node["Color"] = "1;2;3;4";
		var element = builder.BuildComponent(component, () => { });
		var offset = element.Children.Single(x => x.Label == "Offset");
		var color = element.Children.Single(x => x.Label == "Color");

		offset.Kind.Should().Be(EditorElementKind.Vector2);
		offset.Value.Should().Be("1;2");
		color.Kind.Should().Be(EditorElementKind.Vector4);
		color.Value.Should().Be("1;2;3;4");

		offset.Updater!.SetValue("3;4").IsError.Should().BeFalse();
		color.Updater!.SetValue("5;6;7;8").IsError.Should().BeFalse();

		component.Node["Offset"]!.GetValue<string>().Should().Be("3;4");
		component.Node["Color"]!.GetValue<string>().Should().Be("5;6;7;8");
	}


	[Fact]
	public void BuildsIntVectorsLikeFloatVectors()
	{
		using var project = new TempProject();
		var (builder, document) = CreateBuilder(project);

		var component = document.Entities[0].AddComponent("Test.VectorComponent");
		component.Node["IntOffset"] = "1;2";
		component.Node["IntPosition"] = "3;4;5";
		component.Node["IntColor"] = "6;7;8;9";
		var element = builder.BuildComponent(component, () => { });
		var offset = element.Children.Single(x => x.Label == "IntOffset");
		var position = element.Children.Single(x => x.Label == "IntPosition");
		var color = element.Children.Single(x => x.Label == "IntColor");

		offset.Kind.Should().Be(EditorElementKind.Vector2);
		offset.Value.Should().Be("1;2");
		position.Kind.Should().Be(EditorElementKind.Vector3);
		position.Value.Should().Be("3;4;5");
		color.Kind.Should().Be(EditorElementKind.Vector4);
		color.Value.Should().Be("6;7;8;9");

		offset.Updater!.SetValue("10;11").IsError.Should().BeFalse();
		position.Updater!.SetValue("12;13;14").IsError.Should().BeFalse();
		color.Updater!.SetValue("15;16;17;18").IsError.Should().BeFalse();

		component.Node["IntOffset"]!.GetValue<string>().Should().Be("10;11");
		component.Node["IntPosition"]!.GetValue<string>().Should().Be("12;13;14");
		component.Node["IntColor"]!.GetValue<string>().Should().Be("15;16;17;18");
	}


	[Fact]
	public void BuildsListElementsForListsAndArrays()
	{
		using var project = new TempProject();
		var (builder, document) = CreateBuilder(project);
		var changed = false;

		var component = document.Entities[0].AddComponent("Test.ListComponent");
		component.Node["Numbers"] = new JsonArray(1, 2);
		component.Node["Array"] = new JsonArray(3, 4, 5);
		var element = builder.BuildComponent(component, () => changed = true);
		var numbers = element.Children.Single(x => x.Label == "Numbers");
		var array = element.Children.Single(x => x.Label == "Array");

		numbers.Kind.Should().Be(EditorElementKind.List);
		numbers.Value.Should().Be("2");
		numbers.Children.Should().HaveCount(2);
		numbers.Children[0].Kind.Should().Be(EditorElementKind.Text);
		numbers.Children[0].Label.Should().BeEmpty();
		numbers.Children[0].Value.Should().Be("1");

		array.Kind.Should().Be(EditorElementKind.List);
		array.Value.Should().Be("3");

		numbers.Children[0].Updater!.SetValue("9").IsError.Should().BeFalse();
		component.Node["Numbers"]![0]!.GetValue<int>().Should().Be(9);

		numbers.ListEditor!.SetCount(4).IsError.Should().BeFalse();
		component.Node["Numbers"]!.AsArray().Should().HaveCount(4);
		component.Node["Numbers"]![2]!.GetValue<int>().Should().Be(0);

		numbers.ListEditor.Move(0, 3).IsError.Should().BeFalse();
		component.Node["Numbers"]!.AsArray().Select(x => x!.GetValue<int>())
			.Should().Equal(2, 0, 0, 9);

		numbers.ListEditor.BuildEntries().Select(x => x.Value)
			.Should().Equal("2", "0", "0", "9");
		changed.Should().BeTrue();
	}


	[Fact]
	public void BuildsGroupsForObjectListEntries()
	{
		using var project = new TempProject();
		var (builder, document) = CreateBuilder(project);

		var component = document.Entities[0].AddComponent("Test.ListComponent");
		var element = builder.BuildComponent(component, () => { });
		var entries = element.Children.Single(x => x.Label == "Entries");

		entries.Kind.Should().Be(EditorElementKind.List);

		entries.ListEditor!.SetCount(1).IsError.Should().BeFalse();
		component.Node["Entries"]!.AsArray().Should().HaveCount(1);

		var entry = entries.ListEditor.BuildEntries().Single();
		entry.Kind.Should().Be(EditorElementKind.Group);
		entry.Label.Should().Be("SampleEntry");
		entry.Children.Select(x => x.Label).Should()
			.BeEquivalentTo(["Position", "Enabled", "Asset"]);

		var position = entry.Children.Single(x => x.Label == "Position");
		position.Kind.Should().Be(EditorElementKind.Vector3);
		position.Updater!.SetValue("4;5;6").IsError.Should().BeFalse();

		component.Node["Entries"]![0]!["Position"]!.GetValue<string>().Should().Be("4;5;6");
	}


	[Fact]
	public void WritesAVectorInTheEnginesFormat()
	{
		using var project = new TempProject();
		var (builder, document) = CreateBuilder(project);

		var component = document.Entities[0].AddComponent("Test.SampleComponent");
		var element = builder.BuildComponent(component, () => { });
		var position = element.Children.Single(x => x.Label == "Position");

		position.Updater!.SetValue("1;2;3").IsError.Should().BeFalse();

		component.Node["Position"]!.GetValue<string>().Should().Be("1;2;3");
	}


	[Fact]
	public void RejectsAnUnparsableValue()
	{
		using var project = new TempProject();
		var (builder, document) = CreateBuilder(project);

		var component = document.Entities[0].AddComponent("Test.SampleComponent");
		var element = builder.BuildComponent(component, () => { });
		var position = element.Children.Single(x => x.Label == "Position");

		position.Updater!.SetValue("not a vector").IsError.Should().BeTrue();
	}


	[Fact]
	public void WritesAnAssetReference()
	{
		using var project = new TempProject();
		var (builder, document) = CreateBuilder(project);

		var component = document.Entities[0].AddComponent("Test.SampleComponent");
		var element = builder.BuildComponent(component, () => { });
		var asset = element.Children.Single(x => x.Label == "Asset");

		asset.Kind.Should().Be(EditorElementKind.AssetReference);

		var reference = new AssetReferenceInfo
		{
			Discriminator = "Test.SampleAsset",
			Id = AssetId
		};

		asset.Updater!.SetValue(System.Text.Json.JsonSerializer.Serialize(reference))
			.IsError.Should().BeFalse();

		component.Node["Asset"]!["$asset"]!.GetValue<string>().Should().Be("Test.SampleAsset");
		component.Node["Asset"]!["Id"]!.GetValue<string>().Should().Be(AssetId.ToString());
	}


	[Fact]
	public void MarksUnrecognizedComponents()
	{
		using var project = new TempProject();
		var (builder, document) = CreateBuilder(project);

		var component = document.Entities[0].AddComponent("Some.Unknown.Component");
		var element = builder.BuildComponent(component, () => { });

		element.Kind.Should().Be(EditorElementKind.Unsupported);
	}


	[Fact]
	public void BuildsEditorsForAnAssetFile()
	{
		using var project = new TempProject();
		var path = project.Write(
			"Sample.ng.json",
			$$"""
			{
			  "$asset": "Test.SampleAsset",
			  "Id": "{{AssetId}}",
			  "Name": "sample",
			  "Count": 3
			}
			"""
		);

		var types = ProjectTypeScanner.Scan([typeof(SampleComponent).Assembly]);
		var index = new AssetFileIndex(project.Root);
		index.Refresh();
		var builder = new InspectorSchemaBuilder(types, index, TestEngine.JsonOptions);

		var file = index.TryGetById(AssetId)!;
		var document = AssetDocument.Open(file).Value;
		var element = builder.BuildAsset(document);

		element.Children.Select(x => x.Label).Should().BeEquivalentTo(["Name", "Count"]);

		var count = element.Children.Single(x => x.Label == "Count");
		count.Updater!.SetValue("7").IsError.Should().BeFalse();
		document.Root["Count"]!.GetValue<int>().Should().Be(7);
	}


	[Fact]
	public void ShowsEnumValuesByNameAndAcceptsThem()
	{
		using var project = new TempProject();
		var (builder, document) = CreateBuilder(project);

		var component = document.Entities[0].AddComponent("Test.EnumComponent");
		component.Node["Mode"] = 1;

		var element = builder.BuildComponent(component, () => { });
		var mode = element.Children.Single(x => x.Label == "Mode");

		mode.Value.Should().Be("Orthographic");

		mode.Updater!.SetValue("Perspective").IsError.Should().BeFalse();
		component.Node["Mode"]!.GetValue<int>().Should().Be(0);
	}


	[Fact]
	public void HidesTheTransformParentId()
	{
		using var project = new TempProject();
		var (builder, document) = CreateBuilder(project);

		var component = document.Entities[0].AddComponent("NGame.Engine.Transform");
		var element = builder.BuildComponent(component, () => { });

		element.Children.Select(x => x.Label).Should()
			.BeEquivalentTo(["Position", "EulerAngles", "Scale"]);
	}


	private static (InspectorSchemaBuilder Builder, PrefabDocument Document) CreateBuilder(
		TempProject project
	)
	{
		var path = project.Write(
			"Scene.ng.json",
			"""
			{
			  "$asset": "NGame.Engine.Prefab",
			  "Id": "9887B030-0E28-48CD-B84C-D4887951D088",
			  "Name": "Test Scene",
			  "Children": [ { "Id": "19EE72AC-68AD-491E-B40A-BDA3E2287168", "Name": "Entity" } ]
			}
			"""
		);

		var types = ProjectTypeScanner.Scan(
			[typeof(SampleComponent).Assembly, typeof(Transform).Assembly]
		);
		var index = new AssetFileIndex(project.Root);
		index.Refresh();

		var file = new AssetFile(path, Guid.NewGuid(), "NGame.Engine.Prefab", null);
		var document = AssetDocument.Open(file).Value;
		var prefab = new PrefabDocument(document, types, TestEngine.JsonOptions);

		return (new InspectorSchemaBuilder(types, index, TestEngine.JsonOptions), prefab);
	}
}
