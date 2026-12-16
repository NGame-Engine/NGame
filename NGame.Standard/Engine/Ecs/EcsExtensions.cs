namespace NGame.Engine;

public delegate void ActionRef<T>(ref T item);



public static class EcsExtensions
{
	extension(IEcs ecs)
	{
		public TComponent GetComponent<TComponent>(Entity entity) =>
			ecs.GetOptionalComponent<TComponent>(entity)
			?? throw new InvalidOperationException(
				$"No {typeof(TComponent).Name} component for entity {entity.Id}"
			);


		public void EditComponent<TComponent>(
			Entity entity,
			ActionRef<TComponent> update
		)
			where TComponent : struct
		{
			var component = ecs.GetComponent<TComponent>(entity);
			update(ref component);
			ecs.UpdateExistingComponent(entity, component);
		}
	}
}
