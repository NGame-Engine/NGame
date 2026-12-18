using System.Text.Json;
using NGame.Assets;

namespace NGame.Tooling;



/// <summary>
/// Copies an asset list into a pack directory and writes its
/// <c>assetpack.manifest.json</c>. Copies and the manifest are only touched
/// when their content differs, so an unchanged build leaves every timestamp
/// alone.
/// </summary>
public class AssetIndexer
{
	public static string ManifestFileName => AssetConventions.PackManifestFileName;


	/// <summary>
	/// Returns the number of indexed assets.
	/// </summary>
	public int Index(
		string rootDirectory,
		string outputDirectory,
		IReadOnlyList<AssetIndexEntry> entries
	)
	{
		var root = Path.GetFullPath(rootDirectory);
		var output = Path.GetFullPath(outputDirectory);
		var assets = ResolveAssets(root, entries);

		Directory.CreateDirectory(output);

		foreach (var asset in assets)
		{
			CopyIfDifferent(asset.JsonSource, Path.Combine(output, asset.JsonPackPath));

			if (asset.DataSource != null && asset.DataPackPath != null)
			{
				CopyIfDifferent(asset.DataSource, Path.Combine(output, asset.DataPackPath));
			}
		}

		WriteManifest(output, assets);
		Prune(output, assets);

		return assets.Count;
	}


	private static List<ResolvedAsset> ResolveAssets(
		string root,
		IReadOnlyList<AssetIndexEntry> entries
	)
	{
		var assets = new List<ResolvedAsset>(entries.Count);
		var ids = new Dictionary<Guid, string>();
		var packPaths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		AddPackPath(packPaths, ManifestFileName, "the asset index manifest");

		foreach (var entry in entries)
		{
			if (string.IsNullOrEmpty(entry.JsonFilePath))
			{
				throw new InvalidOperationException(
					"An asset list entry has no json source."
				);
			}

			var jsonSource = Resolve(root, entry.JsonFilePath);

			var jsonLink = entry.JsonLink;

			if (string.IsNullOrEmpty(jsonLink) && !string.IsNullOrEmpty(entry.DataLink))
			{
				jsonLink = $"{entry.DataLink}.ng.json";
			}

			var jsonPackPath = ToPackPath(root, entry.JsonFilePath, jsonLink, "json");

			var dataSource = (string?)null;
			var dataPackPath = (string?)null;

			if (!string.IsNullOrEmpty(entry.DataFilePath) ||
				!string.IsNullOrEmpty(entry.CompiledFilePath))
			{
				if (string.IsNullOrEmpty(entry.DataFilePath))
				{
					throw new InvalidOperationException(
						$"Asset '{entry.JsonFilePath}' has a compiled file but no data source."
					);
				}

				var dataLogicalPackPath = ToPackPath(
					root,
					entry.DataFilePath,
					entry.DataLink,
					"data"
				);

				var dataSourcePath = string.IsNullOrEmpty(entry.CompiledFilePath)
					? Resolve(root, entry.DataFilePath)
					: Resolve(root, entry.CompiledFilePath);

				dataSource = dataSourcePath;
				dataPackPath = CombinePackPath(
					dataLogicalPackPath,
					Path.GetFileName(dataSourcePath)
				);

				AddPackPath(packPaths, dataPackPath, entry.DataFilePath);
			}

			var id = ReadAssetId(jsonSource);

			if (ids.TryGetValue(id, out var existingJsonSource))
			{
				throw new InvalidOperationException(
					$"Duplicate asset id '{id}' in '{existingJsonSource}' and " +
					$"'{entry.JsonFilePath}'."
				);
			}

			ids.Add(id, entry.JsonFilePath);
			AddPackPath(packPaths, jsonPackPath, entry.JsonFilePath);

			assets.Add(
				new ResolvedAsset(jsonSource, jsonPackPath, dataSource, dataPackPath, id)
			);
		}

		return assets;
	}


	private static void AddPackPath(
		Dictionary<string, string> packPaths,
		string packPath,
		string source
	)
	{
		if (packPaths.TryGetValue(packPath, out var existingSource))
		{
			throw new InvalidOperationException(
				$"Two assets would be written to '{packPath}': " +
				$"'{existingSource}' and '{source}'."
			);
		}

		packPaths.Add(packPath, source);
	}


	private static string ToPackPath(
		string root,
		string sourcePath,
		string link,
		string field
	) =>
		NormalizePackPath(
			string.IsNullOrEmpty(link)
				? Path.GetRelativePath(root, Resolve(root, sourcePath))
				: link,
			field
		);


	private static string NormalizePackPath(string packPath, string field)
	{
		var normalized = packPath.Replace('\\', '/');

		if (Path.IsPathRooted(packPath) || Path.IsPathRooted(normalized))
		{
			throw new InvalidOperationException(
				$"The {field} pack path '{packPath}' must be relative to the pack."
			);
		}

		var segments = normalized
			.Split('/', StringSplitOptions.RemoveEmptyEntries)
			.Where(x => x != ".")
			.ToArray();

		if (segments.Length == 0 || segments.Contains(".."))
		{
			throw new InvalidOperationException(
				$"The {field} pack path '{packPath}' must stay inside the pack. " +
				"Set Link metadata to choose a path for files outside the project."
			);
		}

		return string.Join('/', segments);
	}


	private static string CombinePackPath(string packPath, string fileName)
	{
		var separatorIndex = packPath.LastIndexOf('/');

		return separatorIndex < 0
			? fileName
			: $"{packPath[..separatorIndex]}/{fileName}";
	}


	private static string Resolve(string root, string path) =>
		Path.IsPathRooted(path)
			? Path.GetFullPath(path)
			: Path.GetFullPath(path, root);


	private static Guid ReadAssetId(string jsonFilePath)
	{
		if (!File.Exists(jsonFilePath))
		{
			throw new InvalidOperationException(
				$"Asset file '{jsonFilePath}' does not exist."
			);
		}

		using var stream = File.OpenRead(jsonFilePath);
		using var document = JsonDocument.Parse(stream);

		if (!document.RootElement.TryGetProperty("Id", out var idElement) ||
			idElement.ValueKind != JsonValueKind.String)
		{
			throw new InvalidOperationException(
				$"Asset file '{jsonFilePath}' has no \"Id\" property."
			);
		}

		if (!Guid.TryParse(idElement.GetString(), out var id))
		{
			throw new InvalidOperationException(
				$"Asset file '{jsonFilePath}' has a malformed \"Id\" property."
			);
		}

		return id;
	}


	private static void CopyIfDifferent(string sourcePath, string destinationPath)
	{
		var source = new FileInfo(sourcePath);

		if (!source.Exists)
		{
			throw new InvalidOperationException(
				$"Asset file '{sourcePath}' does not exist."
			);
		}

		var destination = new FileInfo(destinationPath);

		if (destination.Exists &&
			destination.Length == source.Length &&
			destination.LastWriteTimeUtc == source.LastWriteTimeUtc)
		{
			return;
		}

		Directory.CreateDirectory(destination.DirectoryName!);
		File.Copy(sourcePath, destinationPath, true);
		File.SetLastWriteTimeUtc(destinationPath, source.LastWriteTimeUtc);
	}


	private static void WriteManifest(string output, IReadOnlyList<ResolvedAsset> assets)
	{
		var manifestPath = Path.Combine(output, ManifestFileName);
		var manifest = SerializeManifest(assets);

		if (File.Exists(manifestPath))
		{
			var existing = File.ReadAllBytes(manifestPath);
			if (existing.AsSpan().SequenceEqual(manifest)) return;
		}

		File.WriteAllBytes(manifestPath, manifest);
	}


	private static byte[] SerializeManifest(IReadOnlyList<ResolvedAsset> assets)
	{
		using var stream = new MemoryStream();

		using (var writer = new Utf8JsonWriter(stream))
		{
			writer.WriteStartObject();
			writer.WriteStartArray("assets");

			foreach (var asset in assets.OrderBy(x => x.JsonPackPath, StringComparer.Ordinal))
			{
				writer.WriteStartObject();
				writer.WriteString("id", asset.Id);
				writer.WriteString("json", asset.JsonPackPath);

				if (asset.DataPackPath != null)
				{
					writer.WriteString("data", asset.DataPackPath);
				}

				writer.WriteEndObject();
			}

			writer.WriteEndArray();
			writer.WriteEndObject();
		}

		return stream.ToArray();
	}


	private static void Prune(string output, IReadOnlyList<ResolvedAsset> assets)
	{
		var keep = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ManifestFileName };

		foreach (var asset in assets)
		{
			keep.Add(asset.JsonPackPath);

			if (asset.DataPackPath != null)
			{
				keep.Add(asset.DataPackPath);
			}
		}

		foreach (var file in Directory.EnumerateFiles(output, "*", SearchOption.AllDirectories))
		{
			var relativePath = Path.GetRelativePath(output, file).Replace('\\', '/');

			if (!keep.Contains(relativePath))
			{
				File.Delete(file);
			}
		}

		var directories = Directory
			.EnumerateDirectories(output, "*", SearchOption.AllDirectories)
			.OrderByDescending(x => x.Length);

		foreach (var directory in directories)
		{
			if (!Directory.EnumerateFileSystemEntries(directory).Any())
			{
				Directory.Delete(directory);
			}
		}
	}


	private sealed record ResolvedAsset(
		string JsonSource,
		string JsonPackPath,
		string? DataSource,
		string? DataPackPath,
		Guid Id
	);
}
