namespace NGame.Tooling;



/// <summary>
/// One asset from the build's asset list. Sources are resolved against the
/// project root; links are pack paths that override the source-derived paths;
/// <see cref="CompiledFilePath"/> replaces the data source with a
/// plugin-generated file.
/// </summary>
public sealed record AssetIndexEntry(
	string JsonFilePath,
	string DataFilePath,
	string CompiledFilePath,
	string JsonLink,
	string DataLink
);
