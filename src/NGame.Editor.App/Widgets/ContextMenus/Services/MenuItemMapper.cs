using System.Linq;
using Avalonia.Controls;
using NGame.Editor.App.Widgets.ContextMenus.Views;

namespace NGame.Editor.App.Widgets.ContextMenus.Services;



public static class MenuItemMapper
{
	public static MenuItem Map(MenuEntryViewModel menuEntryViewModel) =>
		new()
		{
			Header = menuEntryViewModel.Header,
			Command = menuEntryViewModel.Command,
			ItemsSource =
				menuEntryViewModel
					.Children
					.Select(Map)
		};
}
