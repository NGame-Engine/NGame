using System;
using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Windows.ObjectSelector.Widgets.ObjectViews;



public class ObjectViewModel(
	Guid id,
	string icon,
	string displayName,
	ICommand chooseObject
) : ReactiveObject
{
	public Guid Id { get; } = id;
	public string Icon { get; } = icon;
	public string DisplayName { get; } = displayName;

	public ICommand ChooseObject { get; } = chooseObject;
}
