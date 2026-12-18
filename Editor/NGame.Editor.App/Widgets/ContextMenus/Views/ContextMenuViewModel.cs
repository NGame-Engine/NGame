using System.Collections.Generic;
using DynamicData.Binding;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.ContextMenus.Views;



public class ContextMenuViewModel(IEnumerable<MenuEntryViewModel> children) : ReactiveObject
{
	public ObservableCollectionExtended<MenuEntryViewModel> Children { get; } = new(children);
}
