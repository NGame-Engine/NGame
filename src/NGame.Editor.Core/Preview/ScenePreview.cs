namespace NGame.Editor.Core.Preview;



public sealed record PreviewColor(byte R, byte G, byte B, byte A)
{
	public static PreviewColor Opaque { get; } = new(255, 255, 255, 255);
}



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



public sealed record ScenePreview(
	IReadOnlyList<PreviewSprite> Sprites,
	float CenterX,
	float CenterY,
	float ViewWidth
);
