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
	private readonly Lock _jsonContentsLock = new();
	private TableOfContents? TableOfContents { get; set; }


	private TableOfContents GetTableOfContents() =>
		TableOfContents ??= tableOfContentsReader.ReadTableOfContents();


	public bool HasAsset(Guid assetId) =>
		GetTableOfContents().AssetEntries.ContainsKey(assetId);


	public string GetAssetJson(Guid assetId)
	{
		lock (_jsonContentsLock)
		{
			if (_jsonContents.TryGetValue(assetId, out var json)) return json;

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
			var newJson = reader.ReadToEnd();

			_jsonContents.Add(assetId, newJson);

			return newJson;
		}
	}


	public async Task<string> GetAssetJsonAsync(
		Guid assetId,
		CancellationToken ct = default
	)
	{
		lock (_jsonContentsLock)
		{
			if (_jsonContents.TryGetValue(assetId, out var json)) return json;
		}

		var assetEntry = GetTableOfContents().AssetEntries[assetId];

		var assetPackFilePath = Path.Combine(
			AssetConventions.AssetPackSubFolder,
			assetEntry.PackName
		);

		await using var stream =
			hostEnvironment
				.ContentRootFileProvider
				.GetFileInfo(assetPackFilePath)
				.CreateReadStream();

		await using var zipArchive = new ZipArchive(stream, ZipArchiveMode.Read);
		var zipArchiveEntry = zipArchive.GetEntry(assetEntry.JsonFilePath)!;
		await using var zipStream = await zipArchiveEntry.OpenAsync(ct);
		using var reader = new StreamReader(zipStream, Encoding.UTF8);
		var newJson = await reader.ReadToEndAsync(ct);

		lock (_jsonContentsLock)
		{
			if (_jsonContents.TryAdd(assetId, newJson)) return newJson;
		}

		throw new InvalidOperationException(
			$"Trying to get asset {assetId} more than once in parallel");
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


	public async Task<byte[]> GetDataAsync(Guid assetId, CancellationToken ct = default)
	{
		var assetEntry = GetTableOfContents().AssetEntries[assetId];

		var filePath =
			assetEntry.DataFilePath ??
			throw new InvalidOperationException($"No data for asset {assetId}");

		var assetPackFilePath = Path.Combine(
			AssetConventions.AssetPackSubFolder,
			assetEntry.PackName
		);

		await using var archiveStream =
			hostEnvironment
				.ContentRootFileProvider
				.GetFileInfo(assetPackFilePath)
				.CreateReadStream();

		await using var zipArchive = new ZipArchive(archiveStream, ZipArchiveMode.Read);
		var zipArchiveEntry = zipArchive.GetEntry(filePath)!;
		await using var zippedFileStream = await zipArchiveEntry.OpenAsync(ct);
		using var memoryStream = new MemoryStream();
		await zippedFileStream.CopyToAsync(memoryStream, ct);
		return memoryStream.ToArray();
	}
}
