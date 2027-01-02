using System.Numerics;
using NGame.Rendering;

namespace NGame.Platform.Desktop.Graphics.Rendering;



internal sealed class RenderFrame(
		RenderList renderList,
		TrianglePipeline trianglePipeline,
		Vector2 viewportSize,
		Matrix4x4 cameraView,
		Matrix4x4 cameraViewProjection
) : IRenderFrame
{
	public Vector2 ViewportSize { get; } = viewportSize;
	public Matrix4x4 CameraView { get; } = cameraView;
	public Matrix4x4 CameraViewProjection { get; } = cameraViewProjection;


	public void Draw(in TriangleDraw draw) =>
			trianglePipeline.Add(renderList, in draw);


	public void Draw(in SpriteDraw draw) =>
		throw new NotSupportedException(
			"Sprite draws are handled by the shared NGame.Rendering.SilkNet renderer."
		);


	public void Draw(in TileMapDraw draw) =>
		throw new NotSupportedException(
			"Tilemap draws are handled by the shared NGame.Rendering.SilkNet renderer."
		);
}
