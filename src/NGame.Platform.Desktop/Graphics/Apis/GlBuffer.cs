using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



internal class GlBuffer(
	LowLevelCalls lowLevelCalls,
	uint id,
	BufferTargetARB bufferTarget,
	BufferUsageARB bufferUsage,
	int count
)
{
	public int Count { get; private set; } = count;
	protected uint Id { get; } = id;
	protected LowLevelCalls LowLevelCalls { get; } = lowLevelCalls;
	private BufferTargetARB BufferTarget { get; set; } = bufferTarget;
	private BufferUsageARB BufferUsage { get; set; } = bufferUsage;


	public static GlBuffer Create<TData>(
		LowLevelCalls levelCalls,
		BufferTargetARB bufferTargetArb,
		BufferUsageARB bufferUsageArb,
		ReadOnlySpan<TData> data
	) where TData : unmanaged
	{
		var id = levelCalls.CreateBuffer(data, bufferTargetArb, bufferUsageArb);
		var count = data.Length;
		return new GlBuffer(levelCalls, id, bufferTargetArb, bufferUsageArb, count);
	}


	public void SetBufferData<TData>(
		ReadOnlySpan<TData> data,
		BufferTargetARB? bufferTargetArb = null,
		BufferUsageARB? bufferUsageArb = null
	) where TData : unmanaged
	{
		BufferTarget = bufferTargetArb ?? BufferTarget;
		BufferUsage = bufferUsageArb ?? BufferUsage;
		LowLevelCalls.SetBufferData(Id, data, BufferTarget, BufferUsage);
		Count = data.Length;
	}


	public void UpdateData<TData>(ReadOnlySpan<TData> data) where TData : unmanaged =>
		LowLevelCalls.UpdateBuffer(Id, data, BufferTarget);


	public void BindBufferBase(uint index) =>
		LowLevelCalls.BindBufferBase(BufferTarget, index, Id);


	public void BindVertexBuffer(uint bindingIndex, nint offset, uint stride) =>
		LowLevelCalls.BindVertexBuffer(bindingIndex, Id, offset, stride);


	public void Delete()
	{
		LowLevelCalls.DeleteBuffer(Id);
	}
}
