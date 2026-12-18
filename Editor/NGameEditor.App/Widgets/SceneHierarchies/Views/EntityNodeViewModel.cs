using System;
using System.Drawing;
using DynamicData.Binding;
using NGameEditor.App.Widgets.ContextMenus.Views;
using ReactiveUI;

namespace NGameEditor.App.Widgets.SceneHierarchies.Views;



public class EntityNodeViewModel(
	Guid id,
	string name,
	bool isRecognized
) : ReactiveObject
{
	public Guid Id { get; } = id;
	public bool IsRecognized { get; } = isRecognized;

	public string Name { get; } = name;

	public string DisplayName =>
		IsRecognized
			? Name
			: $" 🚫 {Name}";

	public Color TextColor =>
		IsRecognized
			? Color.White
			: Color.Red;


	public ContextMenuViewModel ContextMenu { get; } = new([]);
	public ObservableCollectionExtended<EntityNodeViewModel> Children { get; set; } = [];
}
