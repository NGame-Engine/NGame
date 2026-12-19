namespace NGame.Tooling;



// Reads the build's asset list for AssetIndexer. One file per line, five
// '|'-separated fields: json-source|data-source|compiled|json-link|data-link.
// Empty fields are allowed; paths may not contain '|'.
public static class AssetIndexEntryList
{
	public static IReadOnlyList<AssetIndexEntry> ReadFromFile(string assetListPath)
	{
		var entries = new List<AssetIndexEntry>();
		var lineNumber = 0;

		foreach (var line in File.ReadLines(assetListPath))
		{
			lineNumber++;
			if (string.IsNullOrWhiteSpace(line)) continue;

			var fields = line.Split('|');

			if (fields.Length != 5)
			{
				throw new InvalidOperationException(
					$"Asset list '{assetListPath}' line {lineNumber} has " +
					$"{fields.Length} fields, expected 5: " +
					"json-source|data-source|compiled|json-link|data-link."
				);
			}

			entries.Add(
				new AssetIndexEntry(fields[0], fields[1], fields[2], fields[3], fields[4])
			);
		}

		return entries;
	}
}
