namespace NGame.Ecs;



internal class EntityNameRegistry
{
	private readonly Dictionary<Guid, string> _names = [];


	public string? GetName(Guid entityId) => _names.GetValueOrDefault(entityId);


	public void Add(Guid entityId, string name) => _names[entityId] = name;


	public void Remove(Guid entityId) => _names.Remove(entityId);
}
