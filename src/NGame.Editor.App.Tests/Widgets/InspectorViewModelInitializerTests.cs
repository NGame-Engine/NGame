using System.Reactive.Linq;
using AwesomeAssertions;
using DynamicData;
using DynamicData.Binding;
using NGame.Editor.App.Widgets.FileBrowsers.Services;
using NGame.Editor.App.Widgets.FileBrowsers.Views;
using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;
using NGame.Editor.App.Widgets.Inspectors.InspectorViews;
using NGame.Editor.App.Widgets.Inspectors.Services;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.App.Widgets.SceneHierarchies.Views;
using NGame.Editor.Core.History;
using NSubstitute;

namespace NGame.Editor.App.Tests.Widgets;



public class InspectorViewModelInitializerTests
{
	[Fact]
	public void ShowsOnlyTheLastSelectedEntityOrAsset()
	{
		using var project = new TempProject();
		var prefab = project.CreatePrefab();
		var sceneState = new SceneState();
		sceneState.Load(prefab);
		var entityState = sceneState.SceneEntities[0];

		var inspector = new InspectorViewModel();
		var hierarchy = new HierarchyViewModel();
		var selectedEntities = new SelectedEntitiesState();
		var directoryContent = new DirectoryContentViewModel();

		using var binding = hierarchy
			.SelectedEntities
			.ToObservableChangeSet()
			.Transform(x => x.EntityState)
			.Bind(selectedEntities.SelectedEntities)
			.Subscribe();

		var componentMapper = Substitute.For<IInspectorComponentViewModelMapper>();
		componentMapper
			.Map(Arg.Any<EntityState>())
			.Returns(_ => new[] { new TextEditorViewModel("entity", "Entity") });

		var assetMapper = Substitute.For<IAssetInspectorMapper>();
		assetMapper
			.Map(Arg.Any<DirectoryContentItemViewModel>())
			.Returns(_ => new[] { new TextEditorViewModel("asset", "Asset") });

		var initializer = new InspectorViewModelInitializer(
			inspector,
			selectedEntities,
			hierarchy,
			componentMapper,
			directoryContent,
			assetMapper,
			sceneState,
			Substitute.For<IEditorHistory>(),
			Substitute.For<IEditorMutations>()
		);
		initializer.Initialize();

		var entityNode = new EntityNodeViewModel(entityState);
		var file = new DirectoryContentItemViewModel
		{
			Name = "Palette.ng.json",
			FullPath = "Palette.ng.json",
		};

		hierarchy.SelectedEntities.Add(entityNode);

		inspector.Title.Should().Be("Parent");
		inspector.CustomEditors.Select(x => x.Label).Should().Equal("Entity");
		selectedEntities.SelectedEntities.Should().ContainSingle();

		directoryContent.SelectedItems.Add(file);

		inspector.Title.Should().Be("Palette.ng.json");
		inspector.CustomEditors.Select(x => x.Label).Should().Equal("Asset");
		hierarchy.SelectedEntities.Should().BeEmpty();
		selectedEntities.SelectedEntities.Should().BeEmpty();

		hierarchy.SelectedEntities.Add(entityNode);

		inspector.Title.Should().Be("Parent");
		inspector.CustomEditors.Select(x => x.Label).Should().Equal("Entity");
		directoryContent.SelectedItems.Should().BeEmpty();
	}
}
