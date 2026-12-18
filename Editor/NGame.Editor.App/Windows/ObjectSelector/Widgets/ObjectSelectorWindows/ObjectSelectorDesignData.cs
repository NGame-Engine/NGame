using System;
using NGame.Editor.App.Windows.ObjectSelector.Widgets.ObjectViews;
using NGame.Editor.App.Windows.ObjectSelector.Widgets.SelectedObjectViews;
using ReactiveUI;

namespace NGame.Editor.App.Windows.ObjectSelector.Widgets.ObjectSelectorWindows;



public static class ObjectSelectorDesignData
{
	public static ObjectViewModel ObjectExample { get; } =
		new(
			Guid.NewGuid(),
			"❔",
			"NGame.Assets.Example Obj...",
			ReactiveCommand.Create(() => { })
		);

	public static SelectedObjectViewModel SelectedObjectExample { get; } =
		new()
		{
			Name = "Full Name",
			KindName = "NGame.Assets.Example Asset",
			Path = "Examples/Assets/FullName.ngasset"
		};


	public static ObjectSelectorViewModel ObjectSelectorExample { get; } =
		new(SelectedObjectExample)
		{
			FilteredObjects =
			{
				ObjectExample,
				ObjectExample,
				ObjectExample,
				ObjectExample,
				ObjectExample
			}
		};
}
