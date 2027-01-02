using System.Numerics;
using NGame.Rendering.SilkNet.Pipelines;

namespace NGame.Rendering.SilkNet.Graphics;



internal sealed class GlRenderFrame(
	RenderList renderList,
	SpritePipeline spritePipeline,
	TileMapPipeline tileMapPipeline,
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
		spritePipeline.Add(renderList, in draw);


	public void Draw(in TileMapDraw draw) =>
		tileMapPipeline.Add(renderList, in draw);
}
