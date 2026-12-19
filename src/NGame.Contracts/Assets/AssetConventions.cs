namespace NGame.Assets;



/// <summary>
/// File system and JSON names NGame uses for its assets.
/// </summary>
public static class AssetConventions
{
	/// <summary>
	/// Folder inside the output directory that holds the asset packs.
	/// </summary>
	public static string AssetPackSubFolder => "_assetpacks";

	/// <summary>
	/// Name of the file that lists the assets of a pack.
	/// </summary>
	public static string PackManifestFileName => "assetpack.manifest.json";

	/// <summary>
	/// Suffix of the JSON file that describes an asset. The data file it
	/// describes is the same path without this suffix.
	/// </summary>
	public const string SidecarSuffix = ".ng.json";

	/// <summary>
	/// Property that names the asset type of a file.
	/// </summary>
	public const string DiscriminatorPropertyName = "$asset";

	/// <summary>
	/// Property that names the component type inside an entity.
	/// </summary>
	public const string ComponentTypePropertyName = "$type";

	/// <summary>
	/// Property that holds the identity of an asset or entity.
	/// </summary>
	public const string IdPropertyName = "Id";
}
