using System;
using System.Linq;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using NGame.Editor.App.Windows.ObjectSelector.State;

namespace NGame.Editor.App.Windows.ObjectSelector.Widgets.SelectedObjectViews;



public class SelectedObjectInitializer(
	SelectedObjectViewModel selectedObjectViewModel,
	ObjectSelectionState objectSelectionState
)
{
	public void Initialize()
	{
		objectSelectionState
			.SelectedObjects
			.ToObservableChangeSet()
			.ToCollection()
			.Do(objects =>
				{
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

					var objectViewModel = objects.First();
					selectedObjectViewModel.Name = objectViewModel.Name;
					selectedObjectViewModel.KindName = objectViewModel.KindName;
					selectedObjectViewModel.Path = objectViewModel.Path;
				}
			)
			.Subscribe();
	}
}
