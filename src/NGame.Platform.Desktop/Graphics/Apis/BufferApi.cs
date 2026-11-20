using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



public class BufferApi(LowLevelCalls lowLevelCalls)
{
	public void DefineVertexAttributesF(IList<int> sizes)
	{
		var stride = (uint)sizes.Sum() * sizeof(float);
		var index = 0;

		for (uint i = 0; i < sizes.Count; i++)
		{
			lowLevelCalls.EnableVertexAttribArray(i);
			var size = sizes[(int)i];
			lowLevelCalls.VertexAttribPointerF(i, size, stride, index);
			index += size * sizeof(float);
		}
	}


	public uint CreateBuffer<TData>(
		BufferTarget target,
		IList<TData> data,
		BufferUsage usage = BufferUsage.DynamicDraw
	) where TData : unmanaged
	{
		var bufferTargetArb = MapBufferTarget(target);
		var bufferUsageArb = MapBufferUsage(usage);
		return lowLevelCalls.CreateBuffer([.. data], bufferTargetArb, bufferUsageArb);
	}


	public void SetBufferData<TData>(
		BufferTarget bufferTarget,
		uint bufferId,
		ReadOnlySpan<TData> data,
		BufferUsage usage = BufferUsage.DynamicDraw
	) where TData : unmanaged
	{
		var bufferTargetArb = MapBufferTarget(bufferTarget);
		var bufferUsageArb = MapBufferUsage(usage);
		lowLevelCalls.SetBufferData(bufferId, data, bufferTargetArb, bufferUsageArb);
	}


	public void UpdateBuffer<TData>(
		BufferTarget bufferTarget,
		uint bufferId,
		ReadOnlySpan<TData> data
	)
		where TData : unmanaged
	{
		var bufferTargetArb = MapBufferTarget(bufferTarget);
		lowLevelCalls.UpdateBuffer(bufferId, data, bufferTargetArb);
	}


	public void BindBufferBase(BufferTarget bufferTarget, uint index, uint buffer)
	{
		var bufferTargetArb = MapBufferTarget(bufferTarget);
		lowLevelCalls.BindBufferBase(bufferTargetArb, index, buffer);
	}


	private static BufferTargetARB MapBufferTarget(BufferTarget target) =>
		target switch
		{
			BufferTarget.Array => BufferTargetARB.ArrayBuffer,
			BufferTarget.ElementArray => BufferTargetARB.ElementArrayBuffer,
			BufferTarget.Storage => BufferTargetARB.ShaderStorageBuffer,
			_ => throw new ArgumentOutOfRangeException(nameof(target), target, null)
		};


	private static BufferUsageARB MapBufferUsage(BufferUsage usage) =>
		usage switch
		{
			BufferUsage.StaticDraw => BufferUsageARB.StaticDraw,
			BufferUsage.DynamicDraw => BufferUsageARB.DynamicDraw,
			_ => throw new ArgumentOutOfRangeException(nameof(usage), usage, null)
		};
}
