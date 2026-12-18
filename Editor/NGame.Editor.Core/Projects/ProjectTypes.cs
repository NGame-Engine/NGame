namespace NGame.Editor.Core.Projects;



public sealed record AssetTypeInfo(string Name, string Discriminator, Type Type);



public sealed record ComponentTypeInfo(string Name, string Discriminator, Type Type);



/// <summary>
/// The asset and component types a game project declares, including the ones
/// the engine itself ships.
/// </summary>
public sealed class ProjectTypes(
	IReadOnlyList<AssetTypeInfo> assetTypes,
	IReadOnlyList<ComponentTypeInfo> componentTypes
)
{
	public IReadOnlyList<AssetTypeInfo> AssetTypes { get; } = assetTypes;
	public IReadOnlyList<ComponentTypeInfo> ComponentTypes { get; } = componentTypes;


	public AssetTypeInfo? FindAssetType(string discriminator) =>
		AssetTypes.FirstOrDefault(x => x.Discriminator == discriminator);


	public ComponentTypeInfo? FindComponentType(string discriminator) =>
		ComponentTypes.FirstOrDefault(x => x.Discriminator == discriminator);
}
