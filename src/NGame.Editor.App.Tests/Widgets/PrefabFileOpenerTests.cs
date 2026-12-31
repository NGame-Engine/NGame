using System.Text.Json;
using AwesomeAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Widgets.SceneHierarchies.Services;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.Core.Documents;
using NGame.Editor.Core.Projects;
using NSubstitute;

namespace NGame.Editor.App.Tests.Widgets;



public class PrefabFileOpenerTests
{
	private const string ValidScene =
		"""
		{
		  "$asset": "NGame.Engine.Prefab",
		  "Id": "9887B030-0E28-48CD-B84C-D4887951D088",
		  "Name": "Test Scene",
		  "Children": [
		    { "Id": "19EE72AC-68AD-491E-B40A-BDA3E2287168", "Name": "Camera" }
		  ]
		}
		""";

	private const string SceneWithRepeatedId =
		"""
		{
		  "$asset": "NGame.Engine.Prefab",
		  "Id": "9887B030-0E28-48CD-B84C-D4887951D088",
		  "Name": "Test Scene",
		  "Children": [
		    { "Id": "19EE72AC-68AD-491E-B40A-BDA3E2287168", "Name": "Camera" },
		    { "Id": "19EE72AC-68AD-491E-B40A-BDA3E2287168", "Name": "Camera Copy" }
		  ]
		}
		""";

	private const string SceneWithoutId =
		"""
		{
		  "$asset": "NGame.Engine.Prefab",
		  "Id": "9887B030-0E28-48CD-B84C-D4887951D088",
		  "Name": "Test Scene",
		  "Children": [
		    { "Name": "Camera" }
		  ]
		}
		""";


	[Fact]
	public void OpensAValidPrefab()
	{
		using var project = new TempProject();
		var file = project.WritePrefab(ValidScene);
		var (opener, sceneState, editorLogger) = Create();

		opener.Open(file);

		sceneState.Document.Should().NotBeNull();
		editorLogger
			.DidNotReceiveWithAnyArgs()
			.Log(default, null!, null!);
	}


	[Fact]
	public void DoesNotOpenAPrefabWithARepeatedEntityId()
	{
		using var project = new TempProject();
		var file = project.WritePrefab(SceneWithRepeatedId);
		var (opener, sceneState, editorLogger) = Create();

		opener.Open(file);

		sceneState.Document.Should().BeNull();
		editorLogger
			.Received(1)
			.Log(
				LogLevel.Error,
				"Prefab.DuplicateEntityId",
				Arg.Is<string>(x => x.Contains("19EE72AC-68AD-491E-B40A-BDA3E2287168"))
			);
	}


	[Fact]
	public void OpensAPrefabWithAMissingEntityId()
	{
		using var project = new TempProject();
		var file = project.WritePrefab(SceneWithoutId);
		var (opener, sceneState, editorLogger) = Create();

		opener.Open(file);

		sceneState.Document.Should().NotBeNull();

		var generatedId = sceneState.Document!.Entities[0].Id.ToString();
		editorLogger
			.Received(1)
			.Log(
				LogLevel.Warning,
				Arg.Is<string>(x => x.Contains("id")),
				Arg.Is<string>(x => x.Contains("Camera") && x.Contains(generatedId))
			);
	}


	private static (PrefabFileOpener Opener, SceneState SceneState, IEditorLogger EditorLogger) Create()
	{
		var types = new ProjectTypes([], []);
		var jsonOptions = new JsonSerializerOptions();
		var documents = new EditorDocumentStore(types, jsonOptions);

		var session = Substitute.For<ISolutionSession>();
		session.Types.Returns(types);
		session.JsonOptions.Returns(jsonOptions);
		session.Documents.Returns(documents);

		var sessionProvider = Substitute.For<ISolutionSessionProvider>();
		sessionProvider.Current.Returns(session);

		var sceneState = new SceneState();
		var editorLogger = Substitute.For<IEditorLogger>();

		var opener = new PrefabFileOpener(
			sessionProvider,
			sceneState,
			editorLogger,
			NullLogger<PrefabFileOpener>.Instance
		);

		return (opener, sceneState, editorLogger);
	}
}
