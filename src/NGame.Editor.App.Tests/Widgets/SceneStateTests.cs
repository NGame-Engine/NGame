using System.Text.Json;
using AwesomeAssertions;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Prefabs;
using NGame.Editor.Core.Projects;
using NGame.Engine;

namespace NGame.Editor.App.Tests.Widgets;



public class SceneStateTests
{
	[Fact]
	public void ProjectsThePrefabTree()
	{
		using var project = new TempProject();
		var document = project.CreatePrefab();
		var sceneState = new SceneState();

		sceneState.Load(document);

		var parent = sceneState.SceneEntities.Should().ContainSingle().Subject;
		parent.Name.Should().Be("Parent");
		parent.Children.Should().ContainSingle().Which.Name.Should().Be("Child");
		parent.Components.Should().ContainSingle().Which.IsRecognized.Should().BeTrue();
	}


	[Fact]
	public void RebuildsWhenTheStructureChanges()
	{
		using var project = new TempProject();
		var document = project.CreatePrefab();
		var sceneState = new SceneState();
		sceneState.Load(document);

		document.AddEntity(null, "Another");

		sceneState.SceneEntities.Should().HaveCount(2);
	}


	[Fact]
	public void PreservesEntityIdentityWhenTheStructureChanges()
	{
		using var project = new TempProject();
		var document = project.CreatePrefab();
		var sceneState = new SceneState();
		sceneState.Load(document);

		var parent = sceneState.SceneEntities[0];

		document.AddEntity(null, "Another");

		sceneState.SceneEntities[0].Should().BeSameAs(parent);
	}


	[Fact]
	public void AddsAChildUnderAnExistingEntity()
	{
		using var project = new TempProject();
		var document = project.CreatePrefab();
		var sceneState = new SceneState();
		sceneState.Load(document);

		var parent = sceneState.SceneEntities[0];
		parent.Children.Should().ContainSingle();

		document.Entities[0].AddChild("Grandchild");

		sceneState.SceneEntities[0].Should().BeSameAs(parent);
		parent.Children.Should().HaveCount(2);
	}


	[Fact]
	public void NotifiesWhenAnEntityIsRenamed()
	{
		using var project = new TempProject();
		var document = project.CreatePrefab();
		var sceneState = new SceneState();
		sceneState.Load(document);

		var entity = sceneState.SceneEntities[0];
		var notified = false;
		entity.PropertyChanged += (_, _) => notified = true;

		document.Entities[0].Name = "Renamed";

		notified.Should().BeTrue();
		entity.Name.Should().Be("Renamed");
		sceneState.SceneEntities.Should().ContainSingle();
	}


	[Fact]
	public void RefreshesOnlyTheAffectedEntityOnAValueChange()
	{
		using var project = new TempProject();
		var document = project.CreatePrefab();
		var sceneState = new SceneState();
		sceneState.Load(document);
		var history = new EditorHistory();

		history.AddEntity(document, null, "Sibling");
		var parent = sceneState.SceneEntities[0];
		var sibling = sceneState.SceneEntities[1];
		var siblingNotified = false;
		var parentNotified = false;
		sibling.PropertyChanged += (_, _) => siblingNotified = true;
		parent.PropertyChanged += (_, _) => parentNotified = true;

		history.SetEntityName(document, parent.Id, "Renamed").IsError.Should().BeFalse();

		parentNotified.Should().BeTrue();
		siblingNotified.Should().BeFalse();
		parent.Name.Should().Be("Renamed");
	}


	[Fact]
	public void UndoingADeleteRestoresTheEntityAndItsComponents()
	{
		using var project = new TempProject();
		var document = project.CreatePrefab();
		var sceneState = new SceneState();
		sceneState.Load(document);
		var history = new EditorHistory();
		var entityId = document.Entities[0].Id;

		history.RemoveEntity(document, entityId);
		sceneState.SceneEntities.Should().BeEmpty();

		history.Undo();

		var restored = sceneState.SceneEntities.Should().ContainSingle().Subject;
		restored.Id.Should().Be(entityId);
		restored.Components.Should().ContainSingle();
	}


	[Fact]
	public void ClearsTheTree()
	{
		using var project = new TempProject();
		var document = project.CreatePrefab();
		var sceneState = new SceneState();
		sceneState.Load(document);

		sceneState.Clear();

		sceneState.SceneEntities.Should().BeEmpty();
		sceneState.Document.Should().BeNull();
	}
}



internal sealed class TempProject : IDisposable
{
	private readonly string _root =
		Path.Combine(Path.GetTempPath(), $"ngame-editor-app-tests-{Guid.NewGuid():N}");


	public TempProject()
	{
		Directory.CreateDirectory(_root);
	}


	public PrefabDocument CreatePrefab() =>
		CreatePrefab(
			"""
			{
			  "$asset": "NGame.Engine.Prefab",
			  "Id": "9887B030-0E28-48CD-B84C-D4887951D088",
			  "Name": "Test Scene",
			  "Children": [
			    {
			      "Id": "19EE72AC-68AD-491E-B40A-BDA3E2287168",
			      "Name": "Parent",
			      "Components": [ { "$type": "NGame/Engine/Transform" } ],
			      "Children": [
			        { "Id": "2B21BB47-C16A-4B4A-B125-C3DF7DC48CF0", "Name": "Child" }
			      ]
			    }
			  ]
			}
			"""
		);


	public PrefabDocument CreatePrefab(string json)
	{
		var file = WritePrefab(json);
		var document = AssetDocument.Open(file).Value;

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

		return new PrefabDocument(document, types, new JsonSerializerOptions());
	}


	public AssetFile WritePrefab(string json)
	{
		var path = Path.Combine(_root, "Scene.ng.json");
		File.WriteAllText(path, json);

		return new AssetFile(path, Guid.NewGuid(), "NGame.Engine.Prefab", null);
	}


	public void Dispose()
	{
		if (Directory.Exists(_root)) Directory.Delete(_root, true);
	}
}



[Component(Discriminator = TransformConventions.Discriminator)]
internal sealed class TestTransform;
