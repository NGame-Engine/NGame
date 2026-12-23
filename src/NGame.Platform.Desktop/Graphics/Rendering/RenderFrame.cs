using System.Numerics;
using NGame.Rendering;

namespace NGame.Platform.Desktop.Graphics.Rendering;



internal sealed class RenderFrame(
		RenderList renderList,
		TrianglePipeline trianglePipeline,
		Vector2 viewportSize
) : IRenderFrame
{
	public Vector2 ViewportSize { get; } = viewportSize;


	public void Draw(in TriangleDraw draw) =>
			trianglePipeline.Add(renderList, in draw);
}
