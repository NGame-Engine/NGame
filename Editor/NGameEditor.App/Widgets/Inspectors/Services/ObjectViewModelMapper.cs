using NGameEditor.App.Windows.ObjectSelector.State;
using NGameEditor.App.Windows.ObjectSelector.Widgets.ObjectViews;

namespace NGameEditor.App.Widgets.Inspectors.Services;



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
