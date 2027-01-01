namespace NGame.Engine;



/// <summary>
/// The identity and display name of an entity, as provided to scripts.
/// </summary>
public readonly record struct Entity(Guid Id, string Name)
{
	public override string ToString() =>
		$"Entity '{Name}' ({Id})";
}
