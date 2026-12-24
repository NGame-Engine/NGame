using System.Runtime.InteropServices;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Rendering;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Rendering;



internal sealed class TrianglePipelineFactory(
		LowLevelCalls lowLevelCalls,
		ShaderApi shaderApi,
		GL gl,
		GlobalDataBuffer globalDataBuffer
) : IFactory<TrianglePipeline>
{
	private const int InitialVertexCapacity = 4096;
	private const int InitialIndexCapacity = 8192;


	public TrianglePipeline Create()
	{
		var vertexArray = lowLevelCalls.GenVertexArray();
		lowLevelCalls.BindVertexArray(vertexArray);

		var vertexBuffer = lowLevelCalls.CreateBuffer(
				new RenderVertex[InitialVertexCapacity],
				BufferTargetARB.ArrayBuffer,
				BufferUsageARB.DynamicDraw
		);
		var indexBuffer = lowLevelCalls.CreateBuffer(
				new uint[InitialIndexCapacity],
				BufferTargetARB.ElementArrayBuffer,
				BufferUsageARB.DynamicDraw
		);

		lowLevelCalls.BindBuffer(BufferTargetARB.ArrayBuffer, vertexBuffer);
		lowLevelCalls.BindBuffer(BufferTargetARB.ElementArrayBuffer, indexBuffer);

		SetupAttribute(
				0u,
				3,
				(uint)Marshal.OffsetOf<RenderVertex>(nameof(RenderVertex.Position))
		);
		SetupAttribute(
				1u,
				4,
				(uint)Marshal.OffsetOf<RenderVertex>(nameof(RenderVertex.Color))
		);
		SetupAttribute(
				2u,
				2,
				(uint)Marshal.OffsetOf<RenderVertex>(nameof(RenderVertex.TextureCoordinate))
		);

		gl.VertexBindingDivisor(0u, 0u);
		lowLevelCalls.BindVertexBuffer(
				0u,
				vertexBuffer,
				0,
				(uint)Marshal.SizeOf<RenderVertex>()
		);

		var program = shaderApi.CompileShader(
				TriangleResources.VertexShader.GetUtf8String(),
				TriangleResources.FragmentShader.GetUtf8String()
		);
		var projectionLocation = shaderApi.GetUniformLocation(
				program,
				"uProjection"
		);
		var transformLocation = shaderApi.GetUniformLocation(
				program,
				"uTransform"
		);

		var whiteTexture = lowLevelCalls.CreateTexture(
				1,
				1,
				[byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue],
				(int)TextureMinFilter.Nearest,
				(int)TextureMagFilter.Nearest,
				(int)TextureWrapMode.ClampToEdge,
				(int)TextureWrapMode.ClampToEdge
		);

		return new TrianglePipeline(
				lowLevelCalls,
				vertexArray,
				vertexBuffer,
				indexBuffer,
				program,
				projectionLocation,
				transformLocation,
				whiteTexture,
				globalDataBuffer
		);
	}


	private void SetupAttribute(uint location, int componentCount, uint offset)
	{
		gl.VertexAttribFormat(
				location,
				componentCount,
				VertexAttribType.Float,
				false,
				offset
		);
		gl.VertexAttribBinding(location, 0u);
		gl.EnableVertexAttribArray(location);
	}
}
