using System.Runtime.CompilerServices;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



public class GlVertexBuffer(
	LowLevelCalls lowLevelCalls,
	uint id,
	BufferTargetARB bufferTarget,
	BufferUsageARB bufferUsage,
	uint bindingIndex,
	uint stride
) : GlBuffer(lowLevelCalls, id, bufferTarget, bufferUsage)
{
	public static GlVertexBuffer Create<TData>(
		LowLevelCalls levelCalls,
		BufferTargetARB bufferTargetArb,
		BufferUsageARB bufferUsageArb,
		ReadOnlySpan<TData> data,
		uint bindingIndex
	) where TData : unmanaged
	{
		var id = levelCalls.CreateBuffer(data, bufferTargetArb, bufferUsageArb);
		return new GlVertexBuffer(
			levelCalls,
			id,
			bufferTargetArb,
			bufferUsageArb,
			bindingIndex,
			(uint)Unsafe.SizeOf<TData>()
		);
	}


	public void BindVertexBuffer(int offset = 0) =>
		LevelCalls.BindVertexBuffer(bindingIndex, Id, (nint)(offset * stride), stride);
}
