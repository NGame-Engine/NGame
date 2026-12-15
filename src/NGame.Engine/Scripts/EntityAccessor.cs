using NGame.Engine;

namespace NGame.Scripts;



internal class EntityAccessor
{
	public Entity? Entity { get; set; }
	
	public Entity GetRequiredEntity() =>
		Entity ?? throw new InvalidOperationException();
}
