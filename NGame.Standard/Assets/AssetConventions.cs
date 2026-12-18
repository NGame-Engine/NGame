namespace NGame.Assets;



/// <summary>
/// File system names NGame uses for its asset packs.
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
}
