using System.Text.Json.Nodes;
using AwesomeAssertions;
using ErrorOr;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Documents;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Persistence;
using NGame.Editor.Core.Prefabs;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.Core.Tests.History;



public class DocumentPersistenceTests
{
	[Fact]
	public async Task SavesEachUndoableStepAndRestoresDiskOnUndo()
	{
		using var project = new TempProject();
		var (prefab, history, persistence) = CreatePrefab(project);

		history.AddEntity(prefab, null, "New Entity").IsError.Should().BeFalse();
		(await persistence.FlushAsync(prefab.Document)).IsError.Should().BeFalse();

		File.ReadAllText(prefab.Document.Source.FilePath)
			.Should().Contain("New Entity");
		prefab.Document.IsDirty.Should().BeFalse();

		history.Undo();
		(await persistence.FlushAsync(prefab.Document)).IsError.Should().BeFalse();

		File.ReadAllText(prefab.Document.Source.FilePath)
			.Should().NotContain("New Entity");
		prefab.Document.IsDirty.Should().BeFalse();

		history.Redo();
		(await persistence.FlushAsync(prefab.Document)).IsError.Should().BeFalse();

		File.ReadAllText(prefab.Document.Source.FilePath)
			.Should().Contain("New Entity");
	}


	[Fact]
	public async Task LatestPendingStateWins()
	{
		using var project = new TempProject();
		var (prefab, history, persistence) = CreatePrefab(project);

		history.AddEntity(prefab, null, "First");
		history.AddEntity(prefab, null, "Second");
		(await persistence.FlushAsync(prefab.Document)).IsError.Should().BeFalse();

		var saved = File.ReadAllText(prefab.Document.Source.FilePath);
		saved.Should().Contain("First");
		saved.Should().Contain("Second");
		prefab.Document.IsDirty.Should().BeFalse();
	}


	[Fact]
	public async Task CoalescedEditIsSavedWhenPendingEditIsFlushed()
	{
		using var project = new TempProject();
		var (prefab, history, persistence) = CreatePrefab(project);
		var componentNode = prefab.Entities[0].Components[0].Node;
		var target = new ValueTarget(
			prefab.Entities[0].Id,
			0,
			NGame.Engine.TransformConventions.Discriminator,
			[JsonPathStep.ForProperty("Scale")]
		);

		var edit = history.SetValue(
			prefab.Document,
			target,
			"Change Scale",
			() =>
			{
				componentNode["Scale"] = "2;2;2";
				return Result.Success;
			},
			"scale"
		);
		edit.IsError.Should().BeFalse(string.Join(
			", ",
			edit.Errors.Select(x => $"{x.Code}: {x.Description}")
		));

		(await persistence.FlushAsync(prefab.Document)).IsError.Should().BeFalse();
		File.ReadAllText(prefab.Document.Source.FilePath)
			.Should().NotContain("2;2;2");

		history.FlushPending();
		(await persistence.FlushAsync(prefab.Document)).IsError.Should().BeFalse();
		File.ReadAllText(prefab.Document.Source.FilePath)
			.Should().Contain("2;2;2");
	}


	[Fact]
	public async Task FailedSaveKeepsDirtyAndCanBeRetried()
	{
		using var project = new TempProject();
		var (prefab, history, persistence) = CreatePrefab(project);
		var path = prefab.Document.Source.FilePath;
		var directory = Path.GetDirectoryName(path)!;

		Directory.Delete(directory, true);

		history.AddEntity(prefab, null, "New Entity");
		var failed = await persistence.FlushAsync(prefab.Document);
		failed.IsError.Should().BeTrue();
		prefab.Document.IsDirty.Should().BeTrue();

		Directory.CreateDirectory(directory);
		var retried = await persistence.SaveAsync(prefab.Document);
		retried.IsError.Should().BeFalse();
		prefab.Document.IsDirty.Should().BeFalse();
		File.ReadAllText(path).Should().Contain("New Entity");
	}


	private static (
		PrefabDocument Prefab,
		EditorHistory History,
		DocumentPersistence Persistence
	) CreatePrefab(TempProject project)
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
			      "Components": [ { "$type": "NGame/Engine/Transform" } ]
			    }
			  ]
			}
			"""
		);
		var types = ProjectTypeScanner.Scan(
			[typeof(SampleComponent).Assembly, typeof(NGame.Engine.Transform).Assembly]
		);
		using var store = new EditorDocumentStore(types, TestEngine.JsonOptions);
		var prefab = store
			.OpenPrefab(new AssetFile(path, Guid.NewGuid(), "NGame.Engine.Prefab", null))
			.Value;
		var persistence = new DocumentPersistence();
		var history = new EditorHistory(persistence);
		return (prefab, history, persistence);
	}
}
