namespace NGame.Editor.Core.Preview;



/// <summary>
/// The tint of a preview sprite.
/// </summary>
public sealed record PreviewColor(byte R, byte G, byte B, byte A)
{
	public static PreviewColor Opaque { get; } = new(255, 255, 255, 255);
}



/// <summary>
/// A textured quad of the scene preview, in world space. The UV rectangle is in
/// pixels of the texture, with Y pointing up. A zero size means the whole
/// texture.
/// </summary>
public sealed record PreviewSprite(
	string TextureFilePath,
	float Left,
	float Bottom,
	float Right,
	float Top,
	int UvX,
	int UvY,
	int UvWidth,
	int UvHeight,
	PreviewColor Color
);



/// <summary>
/// The draw list of a prefab. <see cref="ViewWidth"/> is the width the camera
/// shows, so a viewer derives the height from its own aspect ratio.
/// </summary>
public sealed record ScenePreview(
	IReadOnlyList<PreviewSprite> Sprites,
	float CenterX,
	float CenterY,
	float ViewWidth
);
