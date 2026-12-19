namespace NGame.Editor.Core.Assets;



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
