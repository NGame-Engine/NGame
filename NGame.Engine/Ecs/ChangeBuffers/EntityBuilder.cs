using NGame.Engine;

namespace NGame.Ecs.ChangeBuffers;



internal class EntityBuilder(
	Entity entity,
	ChangeSet changeSet
) : IEntityBuilder
{
	public Entity Entity { get; } = entity;


	public IEntityBuilder WithComponent<TComponent>(TComponent component)
		where TComponent : notnull
	{
		changeSet.AddComponents([component]);
		return this;
	}


	public IEntityBuilder WithComponents(IEnumerable<object> components)
	{
		changeSet.AddComponents(components);
		return this;
	}
}
