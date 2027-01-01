using NGame.Tooling;

if (args.Length < 1)
{
	WriteUsage();
	return 1;
}

var command = args[0];
var options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

for (var i = 1; i < args.Length; i++)
{
	var argument = args[i];

	if (!argument.StartsWith("--", StringComparison.Ordinal) || i + 1 >= args.Length)
	{
		Console.Error.WriteLine($"Unexpected argument '{argument}'.");
		WriteUsage();
		return 1;
	}

	options[argument[2..]] = args[++i];
}

try
{
	return command.ToLowerInvariant() switch
	{
		"index" => Index(options),
		"generate-sidecars" => GenerateSidecars(options),
		"discover-asset-extensions" => DiscoverAssetExtensions(options),
		"merge-asset-extensions" => MergeAssetExtensions(options),
		_ => UnknownCommand(command),
	};
}
catch (Exception exception)
{
	Console.Error.WriteLine(exception.Message);
	return 1;
}


static int Index(IReadOnlyDictionary<string, string> options)
{
	if (!options.TryGetValue("assets", out var assetListPath) ||
		!options.TryGetValue("output", out var outputPath))
	{
		WriteUsage();
		return 1;
	}

	var entries = AssetIndexEntryList.ReadFromFile(assetListPath);
	var assetCount = new AssetIndexer().Index(
		ResolveRoot(options),
		outputPath,
		entries
	);

	Console.WriteLine(
		$"Indexed {assetCount} asset(s) into '{Path.GetFileName(Path.GetFullPath(outputPath))}'.");

	return 0;
}


static int GenerateSidecars(IReadOnlyDictionary<string, string> options)
{
	if (!options.TryGetValue("assets", out var requestListPath) ||
		!options.TryGetValue("pack", out var packName))
	{
		WriteUsage();
		return 1;
	}

	var requests = AssetSidecarRequestList.ReadFromFile(requestListPath);
	var createdPaths = AssetSidecarGenerator.CreateMissing(
		ResolveRoot(options),
		packName,
		requests
	);

	foreach (var createdPath in createdPaths)
	{
		Console.WriteLine($"Created asset file {createdPath}");
	}

	return 0;
}


static int DiscoverAssetExtensions(IReadOnlyDictionary<string, string> options)
{
	options.TryGetValue("assembly", out var assemblyPath);
	var hasReferences = options.TryGetValue("references", out var referenceListPath);

	if ((string.IsNullOrWhiteSpace(assemblyPath) && !hasReferences) ||
		!options.TryGetValue("output", out var outputPath))
	{
		WriteUsage();
		return 1;
	}

	var references = hasReferences
		? File.ReadLines(referenceListPath!)
		: [];

	var entries = AssetDataExtensionDiscovery.Discover(assemblyPath, references);
	AssetDataExtensionList.WriteToFile(outputPath, entries);

	Console.WriteLine(
		$"Discovered {entries.Count} asset data extension(s) into " +
		$"'{Path.GetFileName(Path.GetFullPath(outputPath))}'."
	);

	return 0;
}


static int MergeAssetExtensions(IReadOnlyDictionary<string, string> options)
{
	if (!options.TryGetValue("inputs", out var inputListPath) ||
		!options.TryGetValue("output", out var outputPath))
	{
		WriteUsage();
		return 1;
	}

	var paths = File
		.ReadLines(inputListPath)
		.Where(x => !string.IsNullOrWhiteSpace(x));
	var entries = AssetDataExtensionList.MergeFromFiles(paths);
	AssetDataExtensionList.WriteToFile(outputPath, entries);

	Console.WriteLine(
		$"Merged {entries.Count} asset data extension(s) into " +
		$"'{Path.GetFileName(Path.GetFullPath(outputPath))}'."
	);

	return 0;
}


static int UnknownCommand(string command)
{
	Console.Error.WriteLine($"Unknown command '{command}'.");
	WriteUsage();
	return 1;
}


static string ResolveRoot(IReadOnlyDictionary<string, string> options) =>
	options.TryGetValue("root", out var rootPath)
		? rootPath
		: Directory.GetCurrentDirectory();


static void WriteUsage()
{
	Console.Error.WriteLine("Usage:");
	Console.Error.WriteLine(
		"  ngame index --assets <asset-list> --output <pack-directory> [--root <project-directory>]");
	Console.Error.WriteLine(
		"  ngame generate-sidecars --assets <request-list> --pack <pack-name> [--root <project-directory>]");
	Console.Error.WriteLine(
		"  ngame discover-asset-extensions --assembly <assembly> --output <extension-list> [--references <reference-list>]");
	Console.Error.WriteLine(
		"  ngame merge-asset-extensions --inputs <list-of-extension-lists> --output <extension-list>");
}
