using System.Runtime.InteropServices;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Sprites;



internal class SpriteSystemFactory(
	GlobalDataBuffer globalDataBuffer,
	GL gl,
	LowLevelCalls lowLevelCalls,
	ShaderApi shaderApi,
	IEcs ecs,
	AtlasBuffer atlasBuffer,
	SpriteSorter spriteSorter
) : IFactory<SpriteSystem>
{
	public SpriteSystem Create()
	{
		var vertexArray = lowLevelCalls.GenVertexArray();
		lowLevelCalls.BindVertexArray(vertexArray);


		const uint bindingIndex = 0u;

		var vertexBuffer = GlVertexBuffer.Create(
			lowLevelCalls,
			BufferTargetARB.ArrayBuffer,
			BufferUsageARB.DynamicDraw,
			new GpuSprite[spriteSorter.Capacity],
			bindingIndex
		);
		
		SetupInstanceAttribute(
			0u,
			(uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.Color))
		);

		SetupInstanceAttribute(
			1u,
			(uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.MatrixPart1))
		);

		SetupInstanceAttribute(
			2u,
			(uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.Position))
		);

		gl.VertexAttribIFormat(
			3u,
			4,
			VertexAttribIType.Int,
			(uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.RectangleId))
		);
		gl.VertexAttribBinding(3u, bindingIndex);
		gl.EnableVertexAttribArray(3u);


		void SetupInstanceAttribute(uint attributeIndex, uint relativeOffset)
		{
			gl.VertexAttribFormat(
				attributeIndex,
				4,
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


		return new SpriteSystem(
			globalDataBuffer,
			ecs,
			lowLevelCalls,
			vertexArray,
			vertexBuffer,
			atlasBuffer,
			spriteSorter,
			program
		);
	}
}
