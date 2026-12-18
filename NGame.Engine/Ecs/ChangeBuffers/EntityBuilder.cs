namespace NGame.Ecs.ChangeBuffers;



internal class EntityBuilder(
	Guid entityId,
	ChangeSet changeSet
) : IEntityBuilder
{
	public Guid EntityId { get; } = entityId;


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
