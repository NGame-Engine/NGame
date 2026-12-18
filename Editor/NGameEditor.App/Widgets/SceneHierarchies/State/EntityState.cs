using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using ReactiveUI;

namespace NGameEditor.App.Widgets.SceneHierarchies.State;



public class EntityState(
	Guid id,
	string name,
	IEnumerable<ComponentState> components
) : ReactiveObject
{
	public Guid Id { get; } = id;

	public string Name { get; } = name;


	public ObservableCollection<ComponentState> Components { get; } = new(components);
}
