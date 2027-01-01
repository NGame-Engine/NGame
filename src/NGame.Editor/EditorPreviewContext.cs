namespace NGame.Editor;



/// <summary>
/// Describes the file a plugin creates a preview image for.
/// </summary>
public sealed class EditorPreviewContext(
	string filePath,
	string? assetDiscriminator,
	int size,
	CancellationToken cancellationToken
)
{
	/// <summary>
	/// Absolute path of the file to preview. For an asset with a data file,
	/// this is the data file; otherwise it is the file shown in the tree.
	/// </summary>
	public string FilePath { get; } = filePath;


	/// <summary>
	/// The asset discriminator when the file is an asset, or <c>null</c> for
	/// a plain file.
	/// </summary>
	public string? AssetDiscriminator { get; } = assetDiscriminator;


	/// <summary>
	/// Requested maximum edge length of the preview image in pixels.
	/// </summary>
	public int Size { get; } = size;


	/// <summary>
	/// Cancelled when the editor no longer needs the preview.
	/// </summary>
	public CancellationToken CancellationToken { get; } = cancellationToken;
}
