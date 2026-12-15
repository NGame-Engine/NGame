#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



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


		public IComponentWrapper<TComponent> GetComponentWrapper<TComponent>(Entity entity)
			where TComponent : struct =>
			new ComponentWrapper<TComponent>(ecs, entity);
	}
}
