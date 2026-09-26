namespace NGame.Assets.ZipStorages;



internal class TableOfContents(Dictionary<Guid, AssetEntry> assetEntries)
{
	public Dictionary<Guid, AssetEntry> AssetEntries { get; } = assetEntries;
}



internal class AssetEntry(string packName, string jsonFilePath, string? dataFilePath)
{
	public string PackName { get; } = packName;
	public string JsonFilePath { get; } = jsonFilePath;
	public string? DataFilePath { get; } = dataFilePath;
}
