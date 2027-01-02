using System.Numerics;
using NGame.Rendering.Vulkan.Graphics;

namespace NGame.Rendering.Vulkan;



internal sealed class VulkanRenderFrame(
	RenderList renderList,
	VulkanSpritePipeline spritePipeline,
	VulkanTileMapPipeline tileMapPipeline,
	VulkanTrianglePipeline trianglePipeline,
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
