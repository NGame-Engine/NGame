using System.Text.Json;
using AwesomeAssertions;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers.Services;
using NGame.Editor.App.Widgets.FileBrowsers.Views;
using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;
using NGame.Editor.App.Widgets.Inspectors.Services;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Documents;
using NGame.Editor.Core.Projects;
using NSubstitute;

namespace NGame.Editor.App.Tests.Widgets;



public class AssetInspectorMapperTests
{
	[Fact]
	public void SummarizesPrefabsInsteadOfShowingGenericEditors()
	{
		using var project = new TempProject();
		var prefab = project.CreatePrefab();
		var assetFile = prefab.Document.Source;

		var assets = Substitute.For<IAssetFileIndex>();
		assets.Files.Returns([assetFile]);

		var types = new ProjectTypes([], []);
		var jsonOptions = new JsonSerializerOptions();

		var session = Substitute.For<ISolutionSession>();
		session.Assets.Returns(assets);
		session.Types.Returns(types);
		session.JsonOptions.Returns(jsonOptions);
		session.Documents.Returns(new EditorDocumentStore(types, jsonOptions));

		var sessionProvider = Substitute.For<ISolutionSessionProvider>();
		sessionProvider.Current.Returns(session);

		var editorElementMapper = Substitute.For<IEditorElementMapper>();
		var mapper = new AssetInspectorMapper(
			sessionProvider,
			editorElementMapper,
			Substitute.For<IEditorLogger>()
		);

		var editors = mapper
			.Map(new DirectoryContentItemViewModel
			{
				Name = "Scene.ng.json",
				FullPath = assetFile.FilePath,
			})
			.Select(x => x.Should().BeOfType<TextEditorViewModel>().Subject)
			.ToArray();

		editors.Select(x => x.Label).Should().Equal("Name", "File", "Entities");
		editors.Select(x => x.Text).Should().Equal("Test Scene", "Scene.ng.json", "2");
		editors.Should().OnlyContain(x => x.IsReadOnly);
		editorElementMapper.DidNotReceiveWithAnyArgs().Map(default!, default);
	}
}
