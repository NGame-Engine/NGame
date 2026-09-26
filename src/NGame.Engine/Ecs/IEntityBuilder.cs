using NGame.Engine;

namespace NGame.Ecs;



public interface IEntityBuilder
{
	Entity Entity { get; }


	IEntityBuilder WithComponent<TComponent>(TComponent component)
		where TComponent : notnull;


	IEntityBuilder WithComponents(IEnumerable<object> components);
}
