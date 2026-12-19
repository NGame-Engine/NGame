using System;
using System.Collections.Generic;
using System.Linq;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers.Views;
using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;
using NGame.Editor.App.Widgets.Inspectors.Services;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.Core.Assets;

namespace NGame.Editor.App.Widgets.FileBrowsers.Services;



public interface IAssetInspectorMapper
{
	IEnumerable<CustomEditorViewModel> Map(DirectoryContentItemViewModel directoryContentItemViewModel);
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

		var result = AssetDocument.Open(assetFile);
		if (result.IsError)
		{
			editorLogger.Log(result.Errors);
			return [];
		}

		var document = result.Value;

		var element = session.Inspector.BuildAsset(document, () => Save(document));

		return element.Children.Select(x => editorElementMapper.Map(x));
	}


	private void Save(AssetDocument document)
	{
		var result = document.Save();
		if (result.IsError) editorLogger.Log(result.Errors);
	}
}
