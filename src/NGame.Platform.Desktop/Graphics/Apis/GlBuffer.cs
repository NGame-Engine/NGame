using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



public class GlBuffer(
	LowLevelCalls lowLevelCalls,
	uint id,
	BufferTargetARB bufferTarget,
	BufferUsageARB bufferUsage
)
{
	public LowLevelCalls LevelCalls { get; } = lowLevelCalls;
	public uint Id { get; } = id;
	public BufferTargetARB BufferTarget { get; private set; } = bufferTarget;
	public BufferUsageARB BufferUsage { get; private set; } = bufferUsage;


	public static GlBuffer Create<TData>(
		LowLevelCalls levelCalls,
		BufferTargetARB bufferTargetArb,
		BufferUsageARB bufferUsageArb,
		ReadOnlySpan<TData> data
	) where TData : unmanaged
	{
		var id = levelCalls.CreateBuffer(data, bufferTargetArb, bufferUsageArb);
		return new GlBuffer(levelCalls, id, bufferTargetArb, bufferUsageArb);
	}


	public void SetBufferData<TData>(
		ReadOnlySpan<TData> data,
		BufferTargetARB? bufferTargetArb = null,
		BufferUsageARB? bufferUsageArb = null
	) where TData : unmanaged
	{
		BufferTarget = bufferTargetArb ?? BufferTarget;
		BufferUsage = bufferUsageArb ?? BufferUsage;
		LevelCalls.SetBufferData(Id, data, BufferTarget, BufferUsage);
	}


	public void UpdateData<TData>(ReadOnlySpan<TData> data) where TData : unmanaged =>
		LevelCalls.UpdateBuffer(Id, data, BufferTarget);


	public void BindBufferBase(uint index) =>
		LevelCalls.BindBufferBase(BufferTarget, index, Id);


	public void BindVertexBuffer(uint bindingIndex, nint offset, uint stride) =>
		LevelCalls.BindVertexBuffer(bindingIndex, Id, offset, stride);


	public void Delete()
	{
		LevelCalls.DeleteBuffer(Id);
	}
}
