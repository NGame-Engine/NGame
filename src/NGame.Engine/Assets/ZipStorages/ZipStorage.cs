using System.IO.Compression;
using System.Text;
using Microsoft.Extensions.Hosting;

namespace NGame.Assets.ZipStorages;



internal class ZipStorage(
	IHostEnvironment hostEnvironment,
	TableOfContentsReader tableOfContentsReader
) : IAssetStorage
{
	private readonly Dictionary<Guid, string> _jsonContents = [];
	private TableOfContents? TableOfContents { get; set; }


	private TableOfContents GetTableOfContents() =>
		TableOfContents ??= tableOfContentsReader.ReadTableOfContents();


	public bool HasAsset(Guid assetId) =>
		GetTableOfContents().AssetEntries.ContainsKey(assetId);


	public string GetAssetJson(Guid assetId)
	{
		if (_jsonContents.TryGetValue(assetId, out var storedJson)) return storedJson;


		var assetEntry = GetTableOfContents().AssetEntries[assetId];

		var assetPackFilePath = Path.Combine(
			AssetConventions.AssetPackSubFolder,
			assetEntry.PackName
		);

		using var stream =
			hostEnvironment
				.ContentRootFileProvider
				.GetFileInfo(assetPackFilePath)
				.CreateReadStream();

		using var zipArchive = new ZipArchive(stream, ZipArchiveMode.Read);
		var zipArchiveEntry = zipArchive.GetEntry(assetEntry.JsonFilePath)!;
		using var zipStream = zipArchiveEntry.Open();
		using var reader = new StreamReader(zipStream, Encoding.UTF8);
		var json = reader.ReadToEnd();
		_jsonContents.Add(assetId, json);

		return json;
	}


	byte[] IAssetStorage.GetData(Guid assetId)
	{
		var assetEntry = GetTableOfContents().AssetEntries[assetId];

		var filePath =
			assetEntry.DataFilePath ??
			throw new InvalidOperationException($"No data for asset {assetId}");

		var assetPackFilePath = Path.Combine(
			AssetConventions.AssetPackSubFolder,
			assetEntry.PackName
		);

		using var archiveStream =
			hostEnvironment
				.ContentRootFileProvider
				.GetFileInfo(assetPackFilePath)
				.CreateReadStream();

		using var zipArchive = new ZipArchive(archiveStream, ZipArchiveMode.Read);
		var zipArchiveEntry = zipArchive.GetEntry(filePath)!;
		using var zippedFileStream = zipArchiveEntry.Open();
		using var memoryStream = new MemoryStream();
		zippedFileStream.CopyTo(memoryStream);
		return memoryStream.ToArray();
	}
}
