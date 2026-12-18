using NGame.Engine;

namespace NGameEditor.Core.Preview;



/// <summary>
/// A textured quad of the scene preview, in world space. The UV rectangle is
/// in pixels of the texture, with Y pointing up.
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
	IntVector4 Color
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
