using NGame.Engine;

namespace NGame.Scripts;



internal class EntityAccessor
{
	private Guid? _entityId;


	public Guid EntityId
	{
		get => _entityId ?? throw new InvalidOperationException();
		set => _entityId = value;
	}

	public string EntityName { get; set; } = "Entity";


	public Entity GetRequiredEntity() => new(EntityId, EntityName);
}
