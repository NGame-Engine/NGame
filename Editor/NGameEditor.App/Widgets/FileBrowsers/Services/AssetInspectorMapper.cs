using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using NGameEditor.App.Widgets.FileBrowsers.Views;
using NGameEditor.App.Widgets.Inspectors.CustomEditorViews;
using NGameEditor.Bridge;
using NGameEditor.Bridge.InterProcessCommunication;
using NGameEditor.Bridge.Results;
using NGameEditor.Bridge.Shared;

namespace NGameEditor.App.Widgets.FileBrowsers.Services;



public interface IAssetInspectorMapper
{
	IEnumerable<CustomEditorViewModel> Map(DirectoryContentItemViewModel directoryContentItemViewModel);
}



public class AssetInspectorMapper(
	IClientRunner<IBackendApi> clientRunner,
	ILogger<AssetInspectorMapper> logger,
	IUiElementDtoMapper uiElementDtoMapper
) : IAssetInspectorMapper
{
	public IEnumerable<CustomEditorViewModel> Map(DirectoryContentItemViewModel directoryContentItemViewModel)
	{
		var path = new CompatibleAbsolutePath(directoryContentItemViewModel.Name);

		var viewModelsResult =
			clientRunner
				.GetClientService()
				.Then(x => x.GetEditorForAsset(path))
				.Then(x =>
					x
						.Children
						.Select(uiElementDtoMapper.Map)
				)
				.IfError(logger.Log);

		return
			viewModelsResult.HasError
				? Array.Empty<CustomEditorViewModel>()
				: viewModelsResult.SuccessValue!;
	}
}
