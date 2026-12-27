using NGame.Engine;

namespace NGame.Editor.Core.Projects;



public sealed record AssetTypeInfo(
	string Name,
	string Discriminator,
	Type Type,
	IReadOnlyList<string> DataExtensions
);



public sealed record ComponentTypeInfo(string Name, string Discriminator, Type Type);



public sealed class ProjectTypes(
	IReadOnlyList<AssetTypeInfo> assetTypes,
	IReadOnlyList<ComponentTypeInfo> componentTypes,
	IReadOnlyDictionary<string, string>? assetDiscriminatorsByExtension = null
)
{
	public IReadOnlyList<AssetTypeInfo> AssetTypes { get; } = assetTypes;
	public IReadOnlyList<ComponentTypeInfo> ComponentTypes { get; } = componentTypes;

	public IReadOnlyDictionary<string, string> AssetDiscriminatorsByExtension { get; } =
		assetDiscriminatorsByExtension ??
		new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);


	public AssetTypeInfo? FindAssetType(string discriminator) =>
		AssetTypes.FirstOrDefault(x => x.Discriminator == discriminator);


	public ComponentTypeInfo? FindComponentType(string discriminator) =>
		ComponentTypes.FirstOrDefault(x => x.Discriminator == discriminator);


	public string? FindAssetDiscriminatorForExtension(string extension)
	{
		if (!AssetDataExtensions.TryNormalize(extension, out var normalized)) return null;

		return AssetDiscriminatorsByExtension.GetValueOrDefault(normalized);
	}
}
