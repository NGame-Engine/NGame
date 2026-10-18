using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



public partial class GraphicsApi
{
	public uint GenVertexArray() => gl.GenVertexArray();
	public void BindVertexArray(uint id) => gl.BindVertexArray(id);


	public unsafe void DefineVertexAttributesF(IList<int> sizes)
	{
		var stride = (uint)sizes.Sum() * sizeof(float);
		var index = 0;

		for (uint i = 0; i < sizes.Count; i++)
		{
			gl.EnableVertexAttribArray(i);
			var size = sizes[(int)i];

			gl.VertexAttribPointer(
				i,
				size,
				VertexAttribPointerType.Float,
				false,
				stride,
				(void*)index
			);

			index += size * sizeof(float);
		}
	}


	public void DeleteVertexArray(uint id) => gl.DeleteVertexArray(id);


	public uint CreateBuffer<TData>(
		BufferTarget target,
		IList<TData> data,
		BufferUsage usage = BufferUsage.DynamicDraw
	) where TData : unmanaged
	{
		var bufferTargetArb = MapBufferTarget(target);
		var bufferUsageArb = MapBufferUsage(usage);

		var bufferId = gl.GenBuffer();
		gl.BindBuffer(bufferTargetArb, bufferId);
		gl.BufferData(bufferTargetArb, [.. data], bufferUsageArb);
		return bufferId;
	}


	public void SetBufferData<TData>(
		BufferTarget bufferTarget,
		uint bufferId,
		ReadOnlySpan<TData> data,
		BufferUsage usage
	) where TData : unmanaged
	{
		var bufferTargetArb = MapBufferTarget(bufferTarget);
		gl.BindBuffer(bufferTargetArb, bufferId);
		gl.BufferData(bufferTargetArb, data, MapBufferUsage(usage));
	}


	public void UpdateBuffer<TData>(
		BufferTarget bufferTarget,
		uint bufferId,
		ReadOnlySpan<TData> data
	)
		where TData : unmanaged
	{
		var bufferTargetArb = MapBufferTarget(bufferTarget);
		gl.BindBuffer(bufferTargetArb, bufferId);
		gl.BufferSubData(bufferTargetArb, 0, data);
	}


	public void UseBuffer(BufferTarget bufferTarget, uint bufferId, uint index) =>
		gl.BindBufferBase(MapBufferTarget(bufferTarget), index, bufferId);


	public void DeleteBuffer(uint id) => gl.DeleteBuffer(id);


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
