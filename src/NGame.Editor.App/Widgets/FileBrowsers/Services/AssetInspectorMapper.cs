using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers.Views;
using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;
using NGame.Editor.App.Widgets.Inspectors.Services;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.Core.Assets;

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


		return AssetDocument
			.Open(assetFile)
			.Then(x => session.Inspector.BuildAsset(x, () => Save(x)))
			.Then(x =>
				x.Children.Select(element => editorElementMapper.Map(element))
			)
			.ElseDo(editorLogger.Log)
			.Match(x => x, _ => []);
	}


	private void Save(AssetDocument document) =>
		document.Save().ElseDo(editorLogger.Log);
}
