namespace NGame.Assets;



/// <summary>
/// The names a prefab asset file uses. A prefab is the asset that holds an
/// entity tree, so these names are the shape every scene file has.
/// </summary>
public static class PrefabConventions
{
	public const string Discriminator = "NGame.Engine.Prefab";

	public const string Name = "Name";
	public const string Children = "Children";
	public const string Components = "Components";
}
