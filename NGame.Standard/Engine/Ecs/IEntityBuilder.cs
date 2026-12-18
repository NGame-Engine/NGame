namespace NGame.Ecs;



public interface IEntityBuilder
{
	Guid EntityId { get; }


	IEntityBuilder WithComponent<TComponent>(TComponent component)
		where TComponent : notnull;


	IEntityBuilder WithComponents(IEnumerable<object> components);
}
