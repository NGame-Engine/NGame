using System.Collections.Generic;
using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.ContextMenus.Views;



public class MenuEntryViewModel(
	string header,
	ICommand? command,
	IEnumerable<MenuEntryViewModel> children
)
	: ReactiveObject
{
	public MenuEntryViewModel(
		string header,
		IEnumerable<MenuEntryViewModel> children
	) : this(header, null, children)
	{
	}


	public MenuEntryViewModel(
		string header,
		ICommand command
	) : this(header, command, [])
	{
	}


	public string Header { get; } = header;
	public ICommand? Command { get; } = command;
	public List<MenuEntryViewModel> Children { get; } = [.. children];
}
