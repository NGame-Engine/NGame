using System;
using NGame.Editor.App.Windows.ObjectSelector.State;

namespace NGame.Editor.App.Windows.ObjectSelector.Widgets.SelectedObjectViews;



public class SelectedObjectInitializer(
	SelectedObjectViewModel selectedObjectViewModel,
	ObjectSelectionState objectSelectionState
)
{
	public void Initialize()
	{
		objectSelectionState.SelectedObjects.CollectionChanged += (_, _) => UpdateFromSelection();
		UpdateFromSelection();
	}


	private void UpdateFromSelection()
	{
		var objects = objectSelectionState.SelectedObjects;

		if (objects.Count == 0)
		{
			selectedObjectViewModel.Name = "Nothing selected";
			selectedObjectViewModel.KindName = "";
			selectedObjectViewModel.Path = "";
			return;
		}

		if (objects.Count > 1)
		{
			throw new NotSupportedException("Multi-object editing not supported");
		}

		var selected = objects[0];
		selectedObjectViewModel.Name = selected.Name;
		selectedObjectViewModel.KindName = selected.KindName;
		selectedObjectViewModel.Path = selected.Path;
	}
}
