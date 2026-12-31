using System.Text.Json.Nodes;
using AwesomeAssertions;
using ErrorOr;
using Microsoft.Extensions.Logging.Abstractions;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Documents;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Prefabs;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.Core.Tests.History;



public class EditorHistoryTests
{
	private static readonly Guid EntityId =
		Guid.Parse("19EE72AC-68AD-491E-B40A-BDA3E2287168");


	[Fact]
	public void DocumentStoreReturnsSharedDocuments()
	{
		using var project = new TempProject();
		var file = CreatePrefabFile(project);
		var types = CreateTypes();
		using var store = new EditorDocumentStore(types, TestEngine.JsonOptions);

		var first = store.OpenAsset(file).Value;
		var second = store.OpenAsset(file).Value;

		second.Should().BeSameAs(first);
		first.AutoSave.Should().BeTrue();

		var prefab = store.OpenPrefab(file).Value;
		prefab.Document.Should().BeSameAs(first);
		store.OpenPrefab(file).Value.Should().BeSameAs(prefab);
	}


	[Fact]
	public void UndoesAndRedoesAValueWithoutReplacingTheComponentNode()
	{
		using var project = new TempProject();
		var (prefab, history) = CreatePrefab(project);
		var component = prefab.Entities[0].Components[0];
		var componentNode = component.Node;
		var target = ComponentTarget("Position");

		history
			.SetValue(
				prefab.Document,
				target,
				"Change Position",
				() =>
				{
					component.Node["Position"] = "1;2;3";
					return Result.Success;
				}
			)
			.IsError.Should().BeFalse();

		history.Undo();

		prefab.Entities[0].Components[0].Node.Should().BeSameAs(componentNode);
		component.Node["Position"].Should().BeNull();

		history.Redo();

		prefab.Entities[0].Components[0].Node.Should().BeSameAs(componentNode);
		component.Node["Position"]!.GetValue<string>().Should().Be("1;2;3");
	}


	[Fact]
	public void UndoesAndRedoesEntityAndComponentStructure()
	{
		using var project = new TempProject();
		var (prefab, history) = CreatePrefab(project);

		history.AddEntity(prefab, null, "New Entity").IsError.Should().BeFalse();
		var entityId = prefab.Entities.Last().Id;
		prefab.Entities.Should().HaveCount(2);

		history.AddComponent(prefab, entityId, "Test.SampleComponent")
			.IsError.Should().BeFalse();
		prefab.Entities.Last().Components.Should().HaveCount(2);

		history.Undo();
		prefab.Entities.Last().Components.Should().HaveCount(1);

		history.Undo();
		prefab.Entities.Should().HaveCount(1);

		history.Redo();
		prefab.Entities.Should().HaveCount(2);

		history.Redo();
		prefab.Entities.Last().Components.Should().HaveCount(2);
	}


	[Fact]
	public void ValuesInRecreatedEntitiesStillResolveOnUndo()
	{
		using var project = new TempProject();
		var (prefab, history) = CreatePrefab(project);

		history.AddEntity(prefab, null, "New Entity");
		var entityId = prefab.Entities.Last().Id;
		history.AddComponent(prefab, entityId, "Test.SampleComponent");
		var componentNode = prefab.Entities.Last().Components.Last().Node;
		var target = new ValueTarget(
			entityId,
			1,
			"Test.SampleComponent",
			[JsonPathStep.ForProperty("Position")]
		);

		history
			.SetValue(
				prefab.Document,
				target,
				"Change Position",
				() =>
				{
					componentNode["Position"] = "1;2;3";
					return Result.Success;
				}
			)
			.IsError.Should().BeFalse();

		history.RemoveEntity(prefab, entityId);
		history.Undo();
		history.Undo();

		var component = prefab.Entities.Last().Components.Last();
		component.Node["Position"]!.GetValue<string>().Should().Be("0;0;0");
	}


	[Fact]
	public void CoalescesRepeatedValueChangesIntoOneStep()
	{
		using var project = new TempProject();
		var (prefab, history) = CreatePrefab(project);
		var componentNode = prefab.Entities[0].Components[0].Node;
		var target = ComponentTarget("Position");

		SetPosition("1;0;0");
		SetPosition("2;0;0");

		history.UndoDescription.Should().Be("Change Position");
		history.Undo();

		componentNode["Position"].Should().BeNull();
		history.CanUndo.Should().BeFalse();

		void SetPosition(string value) =>
			history
				.SetValue(
					prefab.Document,
					target,
					"Change Position",
					() =>
					{
						componentNode["Position"] = value;
						return Result.Success;
					},
					"position"
				)
				.IsError.Should().BeFalse();
	}


	[Fact]
	public void ANewEditAfterUndoClearsRedo()
	{
		using var project = new TempProject();
		var (prefab, history) = CreatePrefab(project);

		history.AddEntity(prefab, null, "First");
		history.Undo();
		history.CanRedo.Should().BeTrue();

		history.AddEntity(prefab, null, "Second");

		history.CanRedo.Should().BeFalse();
	}


	[Fact]
	public void TracksDirtyThroughSaveAndUndo()
	{
		using var project = new TempProject();
		var (prefab, history) = CreatePrefab(project);

		history.AddEntity(prefab, null, "New Entity");
		prefab.Document.IsDirty.Should().BeTrue();

		prefab.Document.Save().IsError.Should().BeFalse();
		prefab.Document.IsDirty.Should().BeFalse();

		history.Undo();
		prefab.Document.IsDirty.Should().BeTrue();

		history.Redo();
		prefab.Document.IsDirty.Should().BeFalse();
	}


	[Fact]
	public void ClearsHistoryWhenATargetDisappears()
	{
		using var project = new TempProject();
		var types = CreateTypes();
		using var store = new EditorDocumentStore(types, TestEngine.JsonOptions);
		var prefab = store.OpenPrefab(CreatePrefabFile(project)).Value;
		var history = new EditorHistory(logger: NullLogger<EditorHistory>.Instance);
		var componentNode = prefab.Entities[0].Components[0].Node;

		history
			.SetValue(
				prefab.Document,
				ComponentTarget("Position"),
				"Change Position",
				() =>
				{
					componentNode["Position"] = "1;2;3";
					return Result.Success;
				}
			)
			.IsError.Should().BeFalse();

		(prefab.Entities[0].Node["Components"] as JsonArray)!.RemoveAt(0);

		history.Undo();

		history.CanUndo.Should().BeFalse();
		history.CanRedo.Should().BeFalse();
	}


	private static (PrefabDocument Prefab, EditorHistory History) CreatePrefab(
		TempProject project
	)
	{
		var types = CreateTypes();
		using var store = new EditorDocumentStore(types, TestEngine.JsonOptions);
		var prefab = store.OpenPrefab(CreatePrefabFile(project)).Value;
		return (prefab, new EditorHistory());
	}


	private static AssetFile CreatePrefabFile(TempProject project)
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
			      "Components": [ { "$type": "Test.SampleComponent" } ]
			    }
			  ]
			}
			"""
		);

		return new AssetFile(path, Guid.NewGuid(), "NGame.Engine.Prefab", null);
	}


	private static ProjectTypes CreateTypes() =>
		ProjectTypeScanner.Scan(
			[typeof(SampleComponent).Assembly, typeof(NGame.Engine.Transform).Assembly]
		);


	private static ValueTarget ComponentTarget(string property) =>
		new(
			EntityId,
			0,
			"Test.SampleComponent",
			[JsonPathStep.ForProperty(property)]
		);
}
