using ReactiveUI;

namespace NGameEditor.App.Widgets.UserLayouts.UserLayoutViews;



public class UserLayoutViewModel(
	DivisionListViewModel divisionListViewModel
) : ReactiveObject
{
	public DivisionListViewModel Root { get; } = divisionListViewModel;
}
