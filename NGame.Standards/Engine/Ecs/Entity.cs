namespace NGame.Engine;



public sealed class Entity
{
	public Guid Id { get; init; } = Guid.NewGuid();
	public string Name { get; set; } = "Entity";
	public Guid? PrefabId { get; init; }


	public override string ToString() =>
		$"Entity '{Name}' ({Id})";
}
