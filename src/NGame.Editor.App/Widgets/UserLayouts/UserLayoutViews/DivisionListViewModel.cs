using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;



public class DivisionListViewModel : DivisionViewContentBase
{
	public DivisionListViewModel(
			DivisionOrientation orientation,
			IEnumerable<DivisionViewModel> divisionViewModels
	)
	{
		Orientation = orientation;
		Items = [.. divisionViewModels];

		foreach (var item in Items) item.Owner = this;
	}


	public DivisionOrientation Orientation { get; }

	public ObservableCollection<DivisionViewModel> Items { get; }


	public void Remove(DivisionViewModel item)
	{
		if (!Items.Remove(item)) return;

		item.Owner = null;
	}


	public void Replace(DivisionViewModel oldItem, DivisionViewModel newItem)
	{
		var index = Items.IndexOf(oldItem);
		if (index < 0) return;

		oldItem.Owner = null;
		newItem.Owner = this;
		Items[index] = newItem;
	}
}
