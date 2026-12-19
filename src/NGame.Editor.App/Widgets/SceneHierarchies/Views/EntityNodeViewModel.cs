using System;
using Avalonia.Media;
using DynamicData.Binding;
using NGame.Editor.App.Widgets.ContextMenus.Views;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Views;



public class EntityNodeViewModel : ReactiveObject
{
	public EntityState EntityState { get; }


	public EntityNodeViewModel(EntityState entityState)
	{
		EntityState = entityState;

		entityState.PropertyChanged += (_, _) =>
		{
			this.RaisePropertyChanged(nameof(Name));
			this.RaisePropertyChanged(nameof(DisplayName));
			this.RaisePropertyChanged(nameof(IsRecognized));
			this.RaisePropertyChanged(nameof(TextColor));
		};
	}


	public Guid Id => EntityState.Id;
	public bool IsRecognized => EntityState.IsRecognized;
	public string Name => EntityState.Name;

	public string DisplayName =>
		IsRecognized
			? Name
			: $" 🚫 {Name}";


	public IBrush TextColor =>
		IsRecognized
			? Brushes.White
			: Brushes.Red;


	public ContextMenuViewModel ContextMenu { get; } = new([]);
	public ObservableCollectionExtended<EntityNodeViewModel> Children { get; } = [];
}
