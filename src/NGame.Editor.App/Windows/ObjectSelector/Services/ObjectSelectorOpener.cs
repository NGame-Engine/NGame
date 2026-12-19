using System;
using System.Linq;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Windows.ObjectSelector.State;
using NGame.Editor.App.Windows.ObjectSelector.Widgets.ObjectSelectorWindows;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Inspection;
using ReactiveUI;

namespace NGame.Editor.App.Windows.ObjectSelector.Services;



public interface IObjectSelectorOpener
{
	void Open(AssetReferenceInfo assetReferenceInfo, Action<AssetReferenceInfo> onChosen);
}



public class ObjectSelectorOpener(
	IObjectSelectorWindow objectSelectorWindow,
	ObjectSelectionState objectSelectionState,
	ISolutionSessionProvider sessionProvider,
	IEditorLogger editorLogger
) : IObjectSelectorOpener
{
	public void Open(AssetReferenceInfo assetReferenceInfo, Action<AssetReferenceInfo> onChosen)
	{
		objectSelectionState.AvailableObjects.Clear();

		var session = sessionProvider.Current;
		if (session == null)
		{
			editorLogger.LogError(
				"Unable to list assets",
				"The project is not loaded yet."
			);
			return;
		}

		var assetFiles = session.Assets.GetByDiscriminator(assetReferenceInfo.Discriminator);

		objectSelectionState.AvailableObjects.AddRange(
			assetFiles.Select(assetFile => Map(assetFile, assetReferenceInfo, onChosen))
		);

		objectSelectorWindow.Open();
	}


	private SelectableObjectState Map(
		AssetFile assetFile,
		AssetReferenceInfo assetReferenceInfo,
		Action<AssetReferenceInfo> onChosen
	) =>
		new(
			assetFile.Id,
			ReactiveCommand.Create(() =>
			{
				onChosen(new AssetReferenceInfo
				{
					Discriminator = assetReferenceInfo.Discriminator,
					TypeName = assetReferenceInfo.TypeName,
					Id = assetFile.Id,
					FilePath = assetFile.FilePath
				});

				objectSelectorWindow.Hide();
			})
		)
		{
			Name = assetFile.Name,
			KindName = assetReferenceInfo.TypeName,
			Path = assetFile.FilePath
		};
}
