using NGame.Assets;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers.Views;
using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;
using NGame.Editor.App.Widgets.Inspectors.Services;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Prefabs;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.App.Widgets.FileBrowsers.Services;



public interface IAssetInspectorMapper
{
	IEnumerable<CustomEditorViewModel> Map(
		DirectoryContentItemViewModel directoryContentItemViewModel
	);
}



public class AssetInspectorMapper(
	ISolutionSessionProvider sessionProvider,
	IEditorElementMapper editorElementMapper,
	IEditorLogger editorLogger
) : IAssetInspectorMapper
{
	public IEnumerable<CustomEditorViewModel> Map(
		DirectoryContentItemViewModel directoryContentItemViewModel
	)
	{
		var session = sessionProvider.Current;
		var fullPath = directoryContentItemViewModel.FullPath;
		if (session == null || fullPath == null) return [];

		var assetFile = session.Assets.Files.FirstOrDefault(x => x.FilePath == fullPath);
		if (assetFile == null) return [];

		if (assetFile.Discriminator == PrefabConventions.Discriminator)
		{
			return MapPrefab(assetFile, session);
		}

		return session.Documents
			.OpenAsset(assetFile)
			.Then(x => session.Inspector.BuildAsset(x))
			.Then(x =>
				x.Children.Select(element => editorElementMapper.Map(element))
			)
			.ElseDo(editorLogger.Log)
			.Match(x => x, _ => []);
	}


	private IEnumerable<CustomEditorViewModel> MapPrefab(
		AssetFile assetFile,
		ISolutionSession session
	) =>
		session.Documents
			.OpenPrefab(assetFile)
			.Then(x => new CustomEditorViewModel[]
			{
				new TextEditorViewModel(x.Name, "Name", isReadOnly: true),
				new TextEditorViewModel(
					Path.GetFileName(assetFile.FilePath),
					"File",
					isReadOnly: true
				),
				new TextEditorViewModel(
					CountEntities(x.Entities).ToString(),
					"Entities",
					isReadOnly: true
				),
			})
			.ElseDo(editorLogger.Log)
			.Match(x => x, _ => []);


	private static int CountEntities(IEnumerable<PrefabEntity> entities) =>
		entities.Sum(entity => 1 + CountEntities(entity.Children));
}
