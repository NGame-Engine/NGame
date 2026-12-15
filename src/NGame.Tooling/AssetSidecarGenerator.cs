namespace NGame.Tooling;



/// <summary>
/// Creates the <c>{data-file}.ng.json</c> sidecars for data files that do not
/// have one yet. Existing sidecars are never touched, so a stale request list
/// cannot overwrite hand-edited asset files.
/// </summary>
public static class AssetSidecarGenerator
{
	public const string SchemaUrl = "https://ngame-engine.net/schemas/asset/v1/schema.json";


	/// <summary>
	/// Returns the created sidecar paths, relative to the root, slash-separated.
	/// Ids come from <see cref="AssetIdFactory"/>, so regenerating a sidecar
	/// keeps every existing asset reference intact.
	/// </summary>
	public static IReadOnlyList<string> CreateMissing(
		string rootDirectory,
		string packName,
		IReadOnlyList<AssetSidecarRequest> requests,
		Func<AssetSidecarRequest, Guid>? createId = null
	)
	{
		var root = Path.GetFullPath(rootDirectory);
		var idFactory = createId ?? (request =>
			AssetIdFactory.Create(packName, request.JsonFilePath));
		var createdPaths = new List<string>();

		foreach (var request in requests)
		{
			var sidecarPath =
				Path.IsPathRooted(request.JsonFilePath)
					? Path.GetFullPath(request.JsonFilePath)
					: Path.GetFullPath(request.JsonFilePath, root);

			if (File.Exists(sidecarPath)) continue;

			var directory = Path.GetDirectoryName(sidecarPath);
			if (!string.IsNullOrEmpty(directory))
			{
				Directory.CreateDirectory(directory);
			}

			File.WriteAllText(
				sidecarPath,
				CreateContent(request.Discriminator, idFactory(request))
			);

			createdPaths.Add(ToRelativePath(root, sidecarPath));
		}

		return createdPaths;
	}


	private static string CreateContent(string discriminator, Guid id) =>
		string.Join(
			Environment.NewLine,
			"{",
			$"  \"$schema\": \"{SchemaUrl}\",",
			$"  \"$asset\": \"{discriminator}\",",
			$"  \"Id\": \"{id}\"",
			"}"
		) + Environment.NewLine;


	private static string ToRelativePath(string root, string path)
	{
		var relativePath = Path.GetRelativePath(root, path);

		return relativePath
			.Replace(Path.DirectorySeparatorChar, '/')
			.Replace(Path.AltDirectorySeparatorChar, '/');
	}
}
