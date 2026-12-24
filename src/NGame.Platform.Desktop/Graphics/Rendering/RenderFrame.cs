using System.Numerics;
using NGame.Rendering;

namespace NGame.Platform.Desktop.Graphics.Rendering;



internal sealed class RenderFrame(
		RenderList renderList,
		TrianglePipeline trianglePipeline,
		Vector2 viewportSize,
		Matrix4x4 cameraView
) : IRenderFrame
{
	public Vector2 ViewportSize { get; } = viewportSize;
	public Matrix4x4 CameraView { get; } = cameraView;


	public void Draw(in TriangleDraw draw) =>
			trianglePipeline.Add(renderList, in draw);
}
