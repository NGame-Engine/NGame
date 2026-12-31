using System.Runtime.InteropServices;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Sprites;



internal class SpritePipelineFactory(
	GlobalDataBuffer globalDataBuffer,
	GL gl,
	LowLevelCalls lowLevelCalls,
	ShaderApi shaderApi,
	IEcs ecs,
	AtlasBuffer atlasBuffer
) : IFactory<SpritePipeline>
{
	public SpritePipeline Create()
	{
		var vertexArray = lowLevelCalls.GenVertexArray();
		lowLevelCalls.BindVertexArray(vertexArray);


		const uint bindingIndex = 0u;

		var vertexBuffer = GlVertexBuffer.Create(
			lowLevelCalls,
			BufferTargetARB.ArrayBuffer,
			BufferUsageARB.DynamicDraw,
			new GpuSprite[SpritePipeline.InitialCapacity],
			bindingIndex
		);

		SetupColorAttribute(
			0u,
			(uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.Color))
		);

		var transformOffset = (uint)Marshal.OffsetOf<GpuSprite>(
			nameof(GpuSprite.Transform)
		);
		for (var row = 0; row < 4; row++)
		{
			SetupFloatAttribute(
				(uint)(1 + row),
				4,
				transformOffset + (uint)(row * sizeof(float) * 4)
			);
		}

		gl.VertexAttribIFormat(
			5u,
			4,
			VertexAttribIType.Int,
			(uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.RectangleId))
		);
		gl.VertexAttribBinding(5u, bindingIndex);
		gl.EnableVertexAttribArray(5u);

		SetupFloatAttribute(
			6u,
			2,
			(uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.Pivot))
		);


		void SetupColorAttribute(uint attributeIndex, uint relativeOffset)
		{
			gl.VertexAttribFormat(
				attributeIndex,
				4,
				VertexAttribType.UnsignedByte,
				true,
				relativeOffset
			);
			gl.VertexAttribBinding(attributeIndex, bindingIndex);
			gl.EnableVertexAttribArray(attributeIndex);
		}


		void SetupFloatAttribute(
			uint attributeIndex,
			int componentCount,
			uint relativeOffset
		)
		{
			gl.VertexAttribFormat(
				attributeIndex,
				componentCount,
				VertexAttribType.Float,
				false,
				relativeOffset
			);
			gl.VertexAttribBinding(attributeIndex, bindingIndex);
			gl.EnableVertexAttribArray(attributeIndex);
		}

		gl.VertexBindingDivisor(bindingIndex, 1);


		var vertexSource = Resources.VertexShader.GetUtf8String();
		var fragmentSource = Resources.FragmentShader.GetUtf8String();
		var program = shaderApi.CompileShader(vertexSource, fragmentSource);


		return new SpritePipeline(
			globalDataBuffer,
			ecs,
			lowLevelCalls,
			vertexArray,
			vertexBuffer,
			atlasBuffer,
			program
		);
	}
}
