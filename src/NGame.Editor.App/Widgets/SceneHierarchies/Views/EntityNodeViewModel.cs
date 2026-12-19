using System;
using System.ComponentModel;
using System.Reactive.Disposables;
using Avalonia.Media;
using DynamicData.Binding;
using NGame.Editor.App.Widgets.ContextMenus.Views;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Views;



public class EntityNodeViewModel : ReactiveObject, IDisposable
{
	private readonly PropertyChangedEventHandler _onEntityChanged;

	public EntityState EntityState { get; }

	public CompositeDisposable Disposables { get; } = new();


	public EntityNodeViewModel(EntityState entityState)
	{
		EntityState = entityState;

		_onEntityChanged = (_, _) =>
		{
			this.RaisePropertyChanged(nameof(Name));
			this.RaisePropertyChanged(nameof(DisplayName));
			this.RaisePropertyChanged(nameof(IsRecognized));
			this.RaisePropertyChanged(nameof(TextColor));
		};

		entityState.PropertyChanged += _onEntityChanged;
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


	public void Dispose()
	{
		EntityState.PropertyChanged -= _onEntityChanged;
		Disposables.Dispose();
	}
}
