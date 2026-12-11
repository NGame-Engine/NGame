using NGame.Ecs.ChangeBuffers;
using NGame.Ecs.Worlds;
using NGame.Engine;

namespace NGame.Ecs;



internal class EcsImplementation(
	World world,
	ChangeBuffer changeBuffer,
	QueryExecutor queryExecutor
) : IEcs
{
	IEntityBuilder IEcs.AddEntity(string name, Guid? prefabId) =>
		changeBuffer.AddEntity(name, prefabId);


	void IEcs.AddNewComponent<TComponent>(Entity entity, TComponent component) =>
		changeBuffer.AddNewComponent(entity, component);


	public TComponent? GetOptionalComponent<TComponent>(Entity entity)
	{
		if (changeBuffer.TryGetComponent<TComponent>(entity, out var pendingComponent))
		{
			return pendingComponent;
		}

		if (!world.HasEntity(entity))
		{
			throw new InvalidOperationException(
				$"Entity with ID {entity.Id} does not exist");
		}

		return world.TryGetComponent<TComponent>(entity, out var component)
			? component
			: default;
	}


	void IEcs.UpdateExistingComponent<TComponent>(Entity entity, TComponent component)
	{
		var changeSet = changeBuffer.GetOptionalChangeSet(entity);

		if (changeSet != null)
		{
			changeSet.UpdateComponent(component);
			return;
		}

		world.UpdateComponent(entity, component);
	}


	bool IEcs.IsAlive(Entity entity) =>
		world.HasEntity(entity)
		|| changeBuffer.GetOptionalChangeSet(entity)?.IsNew == true;


	void IEcs.DestroyEntity(Entity entity) =>
		changeBuffer.DestroyEntity(entity);


	void IEcs.ApplyChanges() =>
		changeBuffer.ApplyChanges();


	void IEcs.Execute<TQuery, TComponent>(ref TQuery query) =>
		queryExecutor.Execute<TQuery, TComponent>(ref query);


	void IEcs.Execute<
		TQuery, TComponent1, TComponent2>(ref TQuery query) =>
		queryExecutor.Execute<TQuery, TComponent1, TComponent2>(ref query);


	void IEcs.Execute<
		TQuery, TComponent1, TComponent2, TComponent3>(ref TQuery query) =>
		queryExecutor.Execute<
			TQuery, TComponent1, TComponent2, TComponent3>(ref query);


	void IEcs.Execute<
		TQuery, TComponent1, TComponent2, TComponent3, TComponent4>(ref TQuery query) =>
		queryExecutor.Execute<
			TQuery,
			TComponent1, TComponent2, TComponent3, TComponent4>(ref query);


	void IEcs.Execute<
		TQuery, TComponent1, TComponent2, TComponent3, TComponent4,
		TComponent5>(ref TQuery query) =>
		queryExecutor.Execute<
			TQuery,
			TComponent1, TComponent2, TComponent3, TComponent4,
			TComponent5>(ref query);


	void IEcs.Execute<
		TQuery, TComponent1, TComponent2, TComponent3, TComponent4,
		TComponent5, TComponent6>(ref TQuery query) =>
		queryExecutor.Execute<
			TQuery,
			TComponent1, TComponent2, TComponent3, TComponent4,
			TComponent5, TComponent6>(ref query);


	void IEcs.Execute<
		TQuery, TComponent1, TComponent2, TComponent3, TComponent4,
		TComponent5, TComponent6, TComponent7>(ref TQuery query) =>
		queryExecutor.Execute<
			TQuery,
			TComponent1, TComponent2, TComponent3, TComponent4,
			TComponent5, TComponent6, TComponent7>(ref query);


	void IEcs.Execute<
		TQuery, TComponent1, TComponent2, TComponent3, TComponent4,
		TComponent5, TComponent6, TComponent7, TComponent8>(ref TQuery query) =>
		queryExecutor.Execute<
			TQuery,
			TComponent1, TComponent2, TComponent3, TComponent4,
			TComponent5, TComponent6, TComponent7, TComponent8>(ref query);


	void IEcs.Execute<
		TQuery, TComponent1, TComponent2, TComponent3, TComponent4,
		TComponent5, TComponent6, TComponent7, TComponent8,
		TComponent9>(ref TQuery query) =>
		queryExecutor.Execute<
			TQuery,
			TComponent1, TComponent2, TComponent3, TComponent4,
			TComponent5, TComponent6, TComponent7, TComponent8,
			TComponent9>(ref query);
}
