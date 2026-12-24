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
	IEntityBuilder IEcs.AddEntity(string name) =>
		changeBuffer.AddEntity(name);


	void IEcs.AddNewComponent<TComponent>(Guid entityId, TComponent component) =>
		changeBuffer.AddNewComponent(entityId, component);


	public TComponent? GetOptionalComponent<TComponent>(Guid entityId)
	{
		if (changeBuffer.TryGetComponent<TComponent>(entityId, out var pendingComponent))
		{
			return pendingComponent;
		}

		if (!world.HasEntity(entityId))
		{
			throw new InvalidOperationException(
				$"Entity with ID {entityId} does not exist");
		}

		return world.TryGetComponent<TComponent>(entityId, out var component)
			? component
			: default;
	}


	public bool HasComponent<TComponent>(Guid entityId)
	{
		if (changeBuffer.TryGetComponent<TComponent>(entityId, out _))
		{
			return true;
		}

		if (!world.HasEntity(entityId))
		{
			throw new InvalidOperationException(
				$"Entity with ID {entityId} does not exist");
		}

		return world.TryGetComponent<TComponent>(entityId, out _);
	}


	void IEcs.UpdateExistingComponent<TComponent>(
		Guid entityId,
		TComponent component
	)
	{
		var changeSet = changeBuffer.GetOptionalChangeSet(entityId);

		if (changeSet != null)
		{
			changeSet.UpdateComponent(component);
			return;
		}

		world.UpdateComponent(entityId, component);
	}


	bool IEcs.IsAlive(Guid entityId) =>
		world.HasEntity(entityId)
		|| changeBuffer.GetOptionalChangeSet(entityId)?.IsNew == true;


	void IEcs.DestroyEntity(Guid entityId) =>
		changeBuffer.DestroyEntity(entityId);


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
