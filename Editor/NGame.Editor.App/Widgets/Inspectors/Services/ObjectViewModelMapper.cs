using NGame.Editor.App.Windows.ObjectSelector.State;
using NGame.Editor.App.Windows.ObjectSelector.Widgets.ObjectViews;

namespace NGame.Editor.App.Widgets.Inspectors.Services;



public interface IObjectViewModelMapper
{
	ObjectViewModel Map(SelectableObjectState selectableObjectState);
}



public class ObjectViewModelMapper : IObjectViewModelMapper
{
	public ObjectViewModel Map(SelectableObjectState selectableObjectState) =>
		new(
			selectableObjectState.Id,
			"❔",
			selectableObjectState.Name,
			selectableObjectState.ChooseObject
		);
}
