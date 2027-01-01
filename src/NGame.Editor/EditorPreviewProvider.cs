namespace NGame.Editor;



/// <summary>
/// Produces a preview image for a file or asset.
/// Returns PNG bytes, or <c>null</c> when no preview can be made.
/// </summary>
public delegate Task<byte[]?> EditorPreviewProvider(EditorPreviewContext context);
