using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using NGameEditor.App.Widgets.FileBrowsers.Services;
using NGameEditor.App.Widgets.Inspectors.CustomEditorViews;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using NGameEditor.Bridge;
using NGameEditor.Bridge.InterProcessCommunication;
using NGameEditor.Bridge.Results;

namespace NGameEditor.App.Widgets.Inspectors.Services;



public interface IInspectorComponentViewModelMapper
{
	IEnumerable<CustomEditorViewModel> Map(EntityState entityState);
}



public class InspectorComponentViewModelMapper(
	IClientRunner<IBackendApi> clientRunner,
	ILogger<InspectorComponentViewModelMapper> logger,
	IUiElementDtoMapper uiElementDtoMapper
)
	: IInspectorComponentViewModelMapper
{
	public IEnumerable<CustomEditorViewModel> Map(EntityState entityState)
	{
		var viewModelsResult =
			clientRunner
				.GetClientService()
				.Then(x => x.GetEditorForEntity(entityState.Id))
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
