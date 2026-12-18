namespace NGame.Editor.Core.Assets;



/// <summary>
/// An asset sidecar found in a project, with the data file it describes.
/// </summary>
public sealed record AssetFile(
	string FilePath,
	Guid Id,
	string Discriminator,
	string? DataFilePath
)
{
	public string Name => Path.GetFileName(
		FilePath[..^AssetFileConventions.SidecarSuffix.Length]
	);
}
