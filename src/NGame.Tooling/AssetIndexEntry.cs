namespace NGame.Tooling;



// One asset from the build's asset list: sources are resolved against the
// project root, links are pack paths that override the source-derived paths,
// and CompiledFilePath replaces the data source with a plugin-generated file.
public sealed record AssetIndexEntry(
	string JsonFilePath,
	string DataFilePath,
	string CompiledFilePath,
	string JsonLink,
	string DataLink
);
