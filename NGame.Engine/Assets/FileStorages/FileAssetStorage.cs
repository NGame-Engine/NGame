using Microsoft.Extensions.Hosting;
using NGame.Assets.Storages;

namespace NGame.Assets.FileStorages;



internal class FileAssetStorage(
	IHostEnvironment hostEnvironment,
	PackDirectoryReader packDirectoryReader
) : IAssetStorage
{
	private TableOfContents? TableOfContents { get; set; }


	private TableOfContents GetTableOfContents() =>
		TableOfContents ??= packDirectoryReader.ReadTableOfContents();


	public IReadOnlyCollection<Guid> AssetIds =>
		GetTableOfContents().AssetEntries.Keys;


	public bool HasAsset(Guid assetId) =>
		GetTableOfContents().AssetEntries.ContainsKey(assetId);


	public Dictionary<Guid, byte[]> GetAssetJson(IEnumerable<Guid> assetIds)
	{
		var assetEntries = GetTableOfContents().AssetEntries;
		var result = new Dictionary<Guid, byte[]>();

		foreach (var assetId in assetIds)
		{
			var assetEntry = assetEntries[assetId];
			result[assetId] = ReadFile(assetEntry.PackName, assetEntry.JsonFilePath);
		}

		return result;
	}


	public async Task<Dictionary<Guid, byte[]>> GetAssetJsonAsync(
		IEnumerable<Guid> assetIds,
		CancellationToken ct = default
	)
	{
		var assetEntries = GetTableOfContents().AssetEntries;
		var result = new Dictionary<Guid, byte[]>();

		foreach (var assetId in assetIds)
		{
			var assetEntry = assetEntries[assetId];

			await using var stream = OpenFile(assetEntry.PackName, assetEntry.JsonFilePath);
			using var memoryStream = new MemoryStream();
			await stream.CopyToAsync(memoryStream, ct);

			result[assetId] = memoryStream.ToArray();
		}

		return result;
	}


	public byte[] GetData(Guid assetId)
	{
		var assetEntry = GetTableOfContents().AssetEntries[assetId];

		var dataFilePath =
			assetEntry.DataFilePath ??
			throw new InvalidOperationException($"No data for asset {assetId}");

		return ReadFile(assetEntry.PackName, dataFilePath);
	}


	public async Task<byte[]> GetDataAsync(Guid assetId, CancellationToken ct = default)
	{
		var assetEntry = GetTableOfContents().AssetEntries[assetId];

		var dataFilePath =
			assetEntry.DataFilePath ??
			throw new InvalidOperationException($"No data for asset {assetId}");

		await using var stream = OpenFile(assetEntry.PackName, dataFilePath);
		using var memoryStream = new MemoryStream();
		await stream.CopyToAsync(memoryStream, ct);

		return memoryStream.ToArray();
	}


	private byte[] ReadFile(string packName, string relativePath)
	{
		using var stream = OpenFile(packName, relativePath);
		using var memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);

		return memoryStream.ToArray();
	}


	private Stream OpenFile(string packName, string relativePath) =>
		hostEnvironment
			.ContentRootFileProvider
			.GetFileInfo(
				Path.Combine(
					AssetConventions.AssetPackSubFolder,
					packName,
					relativePath
				)
			)
			.CreateReadStream();
}
