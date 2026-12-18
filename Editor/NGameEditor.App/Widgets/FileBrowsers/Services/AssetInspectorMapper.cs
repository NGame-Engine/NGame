using System;
using System.Collections.Generic;
using System.Linq;
using NGameEditor.App.Projects;
using NGameEditor.App.Widgets.FileBrowsers.Views;
using NGameEditor.App.Widgets.Inspectors.CustomEditorViews;
using NGameEditor.App.Widgets.Inspectors.Services;
using NGameEditor.App.Widgets.Progress.Data;
using NGameEditor.Core.Assets;
using NGameEditor.Core.Results;

namespace NGameEditor.App.Widgets.FileBrowsers.Services;



public interface IAssetInspectorMapper
{
	IEnumerable<CustomEditorViewModel> Map(DirectoryContentItemViewModel directoryContentItemViewModel);
}



public class AssetInspectorMapper(
	IProjectSessionProvider sessionProvider,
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
		if (!result.TryGetValue(out var document))
		{
			result.IfError(editorLogger.Log);
			return [];
		}

		var element = session.Inspector.BuildAsset(document, () => Save(document));

		return element.Children.Select(x => editorElementMapper.Map(x));
	}


	private void Save(AssetDocument document) =>
		document.Save().IfError(editorLogger.Log);
}
