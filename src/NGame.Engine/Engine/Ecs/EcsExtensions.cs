namespace NGame.Engine;

public delegate void ActionRef<T>(ref T item);



public static class EcsExtensions
{
	extension(IEcs ecs)
	{
		public TComponent GetComponent<TComponent>(Guid entityId) =>
			ecs.GetOptionalComponent<TComponent>(entityId)
			?? throw new InvalidOperationException(
				$"No {typeof(TComponent).Name} component for entity {entityId}"
			);


		public void EditComponent<TComponent>(
			Guid entityId,
			ActionRef<TComponent> update
		)
			where TComponent : struct
		{
			var component = ecs.GetComponent<TComponent>(entityId);
			update(ref component);
			ecs.UpdateExistingComponent(entityId, component);
		}
	}
}
