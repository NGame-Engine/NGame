using System.Text.Json;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using NGame.Assets.Storages;

namespace NGame.Assets.FileStorages;



internal class PackDirectoryReader(IHostEnvironment hostEnvironment)
{
	public TableOfContents ReadTableOfContents()
	{
		var assetEntries = new Dictionary<Guid, AssetEntry>();

		foreach (var packDirectory in GetPackDirectories())
		{
			var manifestPath = Path.Combine(
				AssetConventions.AssetPackSubFolder,
				packDirectory.Name,
				AssetConventions.PackManifestFileName
			);

			var manifestFile = hostEnvironment
				.ContentRootFileProvider
				.GetFileInfo(manifestPath);

			if (!manifestFile.Exists) continue;

			using var manifestStream = manifestFile.CreateReadStream();

			foreach (var (assetId, assetEntry) in ReadManifest(manifestStream, packDirectory.Name))
			{
				if (assetEntries.TryGetValue(assetId, out var existingEntry))
				{
					throw new InvalidOperationException(
						$"Asset id '{assetId}' appears in packs " +
						$"'{existingEntry.PackName}' and '{packDirectory.Name}'."
					);
				}

				assetEntries.Add(assetId, assetEntry);
			}
		}

		return new TableOfContents(assetEntries);
	}


	private IEnumerable<IFileInfo> GetPackDirectories() =>
		hostEnvironment
			.ContentRootFileProvider
			.GetDirectoryContents(AssetConventions.AssetPackSubFolder)
			.Where(x => x.IsDirectory);


	private static List<(Guid AssetId, AssetEntry AssetEntry)> ReadManifest(
		Stream manifestStream,
		string packName
	)
	{
		using var document = ParseManifest(manifestStream, packName);

		if (!document.RootElement.TryGetProperty("assets", out var assets) ||
			assets.ValueKind != JsonValueKind.Array)
		{
			throw new InvalidOperationException(
				$"Asset pack '{packName}' has a manifest without an 'assets' array."
			);
		}

		var entries = new List<(Guid, AssetEntry)>(assets.GetArrayLength());

		foreach (var asset in assets.EnumerateArray())
		{
			var assetId = Guid.Parse(asset.GetProperty("id").GetString()!);

			var jsonFilePath = ReadPackPath(
				asset.GetProperty("json").GetString()!,
				packName
			);

			var dataFilePath = asset.TryGetProperty("data", out var data)
				? ReadPackPath(data.GetString()!, packName)
				: null;

			entries.Add(
				(assetId, new AssetEntry(packName, jsonFilePath, dataFilePath))
			);
		}

		return entries;
	}


	private static JsonDocument ParseManifest(Stream manifestStream, string packName)
	{
		try
		{
			return JsonDocument.Parse(manifestStream);
		}
		catch (JsonException exception)
		{
			throw new InvalidOperationException(
				$"Asset pack '{packName}' has an invalid manifest.",
				exception
			);
		}
	}


	private static string ReadPackPath(string path, string packName)
	{
		var normalizedPath = path.Replace('\\', '/');

		var escapesPack =
			Path.IsPathRooted(path) ||
			Path.IsPathRooted(normalizedPath) ||
			normalizedPath.Split('/').Any(x => x == "..");

		if (string.IsNullOrWhiteSpace(normalizedPath) || escapesPack)
		{
			throw new InvalidOperationException(
				$"Asset pack '{packName}' has invalid entry path '{path}'."
			);
		}

		return normalizedPath;
	}
}
