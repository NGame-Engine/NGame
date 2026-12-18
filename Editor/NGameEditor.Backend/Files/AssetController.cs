using NGameEditor.Bridge.Files;

namespace NGameEditor.Backend.Files;



public interface IAssetController
{
	List<AssetDescription> GetAssetsOfType(AssetTypeDefinition assetTypeDefinition);
}



internal class AssetController(
	IAssetFileWatcher assetFileWatcher
) : IAssetController
{
	public List<AssetDescription> GetAssetsOfType(AssetTypeDefinition assetTypeDefinition) =>
		assetFileWatcher
			.GetAssetDescriptions()
			.Where(x => x.AssetTypeDefinition.Identifier == assetTypeDefinition.Identifier)
			.ToList();
}
