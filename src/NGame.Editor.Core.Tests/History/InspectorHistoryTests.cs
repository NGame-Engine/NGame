using System.Text.Json;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Inspection;
using NGame.Editor.Core.Prefabs;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.Core.Tests.History;



public class InspectorHistoryTests
{
	private static readonly Guid EntityId =
		Guid.Parse("19EE72AC-68AD-491E-B40A-BDA3E2287168");


	[Fact]
	public void ComponentValueEditIsUndoableThroughTheSchemaBuilder()
	{
		using var project = new TempProject();
		var (builder, prefab, history) = Create(project);
		var component = prefab.Entities[0].Components[1];
		var element = builder.BuildComponent(prefab, EntityId, 1, component);
		var position = element.Children.Single(x => x.Label == "Position");

		position.Updater!.SetValue("1;2;3").IsError.Should().BeFalse();
		component.Node["Position"]!.GetValue<string>().Should().Be("1;2;3");

		history.Undo();

		component.Node["Position"].Should().BeNull();
		history.CanRedo.Should().BeTrue();
	}


	[Fact]
	public void ListEditsAreUndoableThroughTheSchemaBuilder()
	{
		using var project = new TempProject();
		var (builder, prefab, history) = Create(project);
		var component = prefab.Entities[0].Components[0];
		var element = builder.BuildComponent(prefab, EntityId, 0, component);
		var numbers = element.Children.Single(x => x.Label == "Numbers");

		numbers.ListEditor!.SetCount(2).IsError.Should().BeFalse();
		component.Node["Numbers"]!.AsArray().Should().HaveCount(2);

		numbers.ListEditor.SetCount(3).IsError.Should().BeFalse();
		history.Undo();

		component.Node["Numbers"]!.AsArray().Should().HaveCount(2);

		history.Undo();
		component.Node["Numbers"].Should().BeNull();
	}


	[Fact]
	public void ListEntryValueEditIsUndoableThroughTheSchemaBuilder()
	{
		using var project = new TempProject();
		var (builder, prefab, history) = Create(project);
		var component = prefab.Entities[0].Components[0];
		var element = builder.BuildComponent(prefab, EntityId, 0, component);
		var entries = element.Children.Single(x => x.Label == "Entries");

		entries.ListEditor!.SetCount(1).IsError.Should().BeFalse();
		var entry = entries.ListEditor.BuildEntries().Single();
		var enabled = entry.Children.Single(x => x.Label == "Enabled");

		enabled.Updater!.SetValue("true").IsError.Should().BeFalse();
		component.Node["Entries"]![0]!["Enabled"]!.GetValue<bool>().Should().BeTrue();

		history.Undo();

		var restored = component.Node["Entries"]![0] as JsonObject;
		restored.Should().NotBeNull();
		restored!["Enabled"]!.GetValue<bool>().Should().BeFalse();
	}


	[Fact]
	public void AssetPropertyEditIsUndoableThroughTheSchemaBuilder()
	{
		using var project = new TempProject();
		var assetId = Guid.Parse("11111111-1111-1111-1111-111111111111");
		var path = project.Write(
			"Sample.ng.json",
			$$"""
			{
			  "$asset": "Test.SampleAsset",
			  "Id": "{{assetId}}",
			  "Name": "sample",
			  "Count": 3
			}
			"""
		);
		var file = new AssetFile(path, assetId, "Test.SampleAsset", null);
		var types = ProjectTypeScanner.Scan([typeof(SampleComponent).Assembly]);
		var index = new AssetFileIndex(project.Root);
		index.Refresh();
		var history = new EditorHistory();
		var builder = new InspectorSchemaBuilder(
			types,
			index,
			TestEngine.JsonOptions,
			mutations: history
		);
		var document = AssetDocument.Open(file).Value;
		var element = builder.BuildAsset(document);
		var count = element.Children.Single(x => x.Label == "Count");

		count.Updater!.SetValue("7").IsError.Should().BeFalse();
		document.Root["Count"]!.GetValue<int>().Should().Be(7);

		history.Undo();

		document.Root["Count"]!.GetValue<int>().Should().Be(3);
	}


	private static (
		InspectorSchemaBuilder Builder,
		PrefabDocument Prefab,
		EditorHistory History
	) Create(TempProject project)
	{
		var path = project.Write(
			"Scene.ng.json",
			"""
			{
			  "$asset": "NGame.Engine.Prefab",
			  "Id": "9887B030-0E28-48CD-B84C-D4887951D088",
			  "Name": "Test Scene",
			  "Children": [
			    {
			      "Id": "19EE72AC-68AD-491E-B40A-BDA3E2287168",
			      "Name": "Entity",
			      "Components": [
			        { "$type": "Test.ListComponent" },
			        { "$type": "Test.SampleComponent" }
			      ]
			    }
			  ]
			}
			"""
		);
		var types = ProjectTypeScanner.Scan(
			[typeof(SampleComponent).Assembly, typeof(NGame.Engine.Transform).Assembly]
		);
		var index = new AssetFileIndex(project.Root);
		index.Refresh();
		var file = new AssetFile(path, Guid.NewGuid(), "NGame.Engine.Prefab", null);
		var prefab = new PrefabDocument(
			AssetDocument.Open(file).Value,
			types,
			TestEngine.JsonOptions
		);
		var history = new EditorHistory();
		var builder = new InspectorSchemaBuilder(
			types,
			index,
			TestEngine.JsonOptions,
			mutations: history
		);
		return (builder, prefab, history);
	}
}
