#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public sealed class Entity
{
	public Guid Id { get; init; } = Guid.NewGuid();
	public string Name { get; set; } = "Entity";
	public Guid? PrefabId { get; init; }


	public override string ToString() =>
		$"Entity '{Name}' ({Id})";
}
