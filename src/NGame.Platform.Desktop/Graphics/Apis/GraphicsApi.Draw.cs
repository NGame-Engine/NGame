using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



public partial class GraphicsApi
{
	public unsafe void DrawTriangleElements(int count) =>
		gl.DrawElements(
			PrimitiveType.Triangles,
			(uint)count,
			DrawElementsType.UnsignedInt,
			null
		);


	public void DrawTrianglesInstanced(uint count, uint instanceCount) =>
		gl.DrawElementsInstanced(
			PrimitiveType.Triangles,
			count,
			DrawElementsType.UnsignedInt,
			new ReadOnlySpan<int>(),
			instanceCount
		);
}
