using System.Collections.Generic;
using DynamicData.Binding;
using ReactiveUI;

namespace NGameEditor.App.Widgets.ContextMenus.Views;



public class ContextMenuViewModel(IEnumerable<MenuEntryViewModel> children) : ReactiveObject
{
	public ObservableCollectionExtended<MenuEntryViewModel> Children { get; } = new(children);
}
