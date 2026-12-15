namespace NGame.Tooling;



/// <summary>
/// Reads the list of data files that still need a sidecar. One file per line:
/// <c>json-path|discriminator</c>. Paths are resolved relative to the root by
/// <see cref="AssetSidecarGenerator"/>.
/// </summary>
public static class AssetSidecarRequestList
{
	public static IReadOnlyList<AssetSidecarRequest> ReadFromFile(string requestListPath)
	{
		var requests = new List<AssetSidecarRequest>();

		foreach (var line in File.ReadLines(requestListPath))
		{
			if (string.IsNullOrWhiteSpace(line)) continue;

			// Discriminators never contain '|', so the last separator splits a
			// path that might.
			var separatorIndex = line.LastIndexOf('|');
			if (separatorIndex <= 0 || separatorIndex == line.Length - 1) continue;

			var jsonFilePath = line[..separatorIndex];
			var discriminator = line[(separatorIndex + 1)..];

			requests.Add(new AssetSidecarRequest(jsonFilePath, discriminator));
		}

		return requests;
	}
}
