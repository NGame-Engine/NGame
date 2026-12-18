using System;
using Avalonia.Media;
using DynamicData.Binding;
using NGameEditor.App.Widgets.ContextMenus.Views;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using ReactiveUI;

namespace NGameEditor.App.Widgets.SceneHierarchies.Views;



public class EntityNodeViewModel(EntityState entityState) : ReactiveObject
{
	public EntityState EntityState { get; } = entityState;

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
