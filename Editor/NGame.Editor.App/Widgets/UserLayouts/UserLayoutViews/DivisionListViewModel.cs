using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;



public class DivisionListViewModel(
	DivisionOrientation orientation,
	IEnumerable<DivisionViewModel> divisionViewModels
) : DivisionViewContentBase
{
	public DivisionOrientation Orientation { get; } = orientation;
	public ObservableCollection<DivisionViewModel> Items { get; } = [.. divisionViewModels];
}
