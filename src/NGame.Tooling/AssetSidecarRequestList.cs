namespace NGame.Tooling;



// Reads the list of data files that still need a sidecar. One file per line:
// json-path|discriminator. Paths are resolved relative to the root by
// AssetSidecarGenerator.
public static class AssetSidecarRequestList
{
	public static IEnumerable<AssetSidecarRequest> ReadFromFile(string requestListPath) =>
		File
			.ReadLines(requestListPath)
			.Where(x => !string.IsNullOrWhiteSpace(x))
			.Select(x => (Line: x, SeparatorIndex: x.LastIndexOf('|')))
			.Where(x => x.SeparatorIndex > 0)
			.Where(x => x.SeparatorIndex < x.Line.Length - 1)
			.Select(x =>
				new AssetSidecarRequest(
					x.Line[..x.SeparatorIndex],
					x.Line[(x.SeparatorIndex + 1)..]
				)
			);
}
