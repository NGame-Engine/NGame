using System.Text.Json;
using AwesomeAssertions;
using NGame.Editor.App.Widgets.SceneHierarchies.Services;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.Core.Documents;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Persistence;
using NGame.Editor.Core.Projects;
using NGame.Engine;

namespace NGame.Editor.App.Tests.Widgets;



public class EntityCreatorTests
{
	[Fact]
	public async Task AddingAnEntitySavesImmediatelyAndUndoRevertsDisk()
	{
		using var project = new TempProject();
		var file = project.WritePrefab(
			"""
			{
			  "$asset": "NGame.Engine.Prefab",
			  "Id": "9887B030-0E28-48CD-B84C-D4887951D088",
			  "Name": "Test Scene",
			  "Children": [
			    {
			      "Id": "19EE72AC-68AD-491E-B40A-BDA3E2287168",
			      "Name": "Parent",
			      "Components": [ { "$type": "NGame/Engine/Transform" } ]
			    }
			  ]
			}
			"""
		);
		var types = new ProjectTypes(
			[],
			[
				new ComponentTypeInfo(
					"Transform",
					TransformConventions.Discriminator,
					typeof(TestTransform)
				),
			]
		);
		using var store = new EditorDocumentStore(types, new JsonSerializerOptions());
		var prefab = store.OpenPrefab(file).Value;
		var sceneState = new SceneState();
		sceneState.Load(prefab);
		var persistence = new DocumentPersistence();
		var history = new EditorHistory(persistence);
		var creator = new EntityCreator(sceneState, history);

		creator.CreateEntity(null);

		sceneState.SceneEntities.Should().HaveCount(2);
		(await persistence.FlushAsync(prefab.Document)).IsError.Should().BeFalse();
		File.ReadAllText(file.FilePath).Should().Contain("New Entity");
		prefab.Document.IsDirty.Should().BeFalse();

		history.Undo();
		sceneState.SceneEntities.Should().HaveCount(1);
		(await persistence.FlushAsync(prefab.Document)).IsError.Should().BeFalse();
		File.ReadAllText(file.FilePath).Should().NotContain("New Entity");
	}


	[Fact]
	public async Task RenamingSavesAfterFlushAndUndoRevertsDisk()
	{
		using var project = new TempProject();
		var file = project.WritePrefab(
			"""
			{
			  "$asset": "NGame.Engine.Prefab",
			  "Id": "9887B030-0E28-48CD-B84C-D4887951D088",
			  "Name": "Test Scene",
			  "Children": [
			    {
			      "Id": "19EE72AC-68AD-491E-B40A-BDA3E2287168",
			      "Name": "Parent"
			    }
			  ]
			}
			"""
		);
		var types = new ProjectTypes([], []);
		using var store = new EditorDocumentStore(types, new JsonSerializerOptions());
		var prefab = store.OpenPrefab(file).Value;
		var persistence = new DocumentPersistence();
		var history = new EditorHistory(persistence);
		var entityId = prefab.Entities[0].Id;

		history.SetEntityName(prefab, entityId, "Renamed", "rename").IsError.Should().BeFalse();
		history.FlushPending();
		(await persistence.FlushAsync(prefab.Document)).IsError.Should().BeFalse();
		File.ReadAllText(file.FilePath).Should().Contain("Renamed");

		history.Undo();
		(await persistence.FlushAsync(prefab.Document)).IsError.Should().BeFalse();
		var saved = File.ReadAllText(file.FilePath);
		saved.Should().Contain("Parent");
		saved.Should().NotContain("Renamed");
	}
}
