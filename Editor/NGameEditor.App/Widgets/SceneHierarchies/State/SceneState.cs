using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using ReactiveUI;

namespace NGameEditor.App.Widgets.SceneHierarchies.State;



public class SceneState : ReactiveObject
{
	public ObservableCollection<EntityState> SceneEntities { get; } = [];


	public void RemoveAllEntities() => SceneEntities.Clear();
}



public static class SceneStateExtensions
{
	public static ICollection<EntityState>? FindCollectionWithEntity(
		this ICollection<EntityState> entityEntries,
		Guid id
	)
	{
		var containsId = entityEntries.Any(x => x.Id == id);
		if (containsId) return entityEntries;

		throw new NotImplementedException();
	}
}
