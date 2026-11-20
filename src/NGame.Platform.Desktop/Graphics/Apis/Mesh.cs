namespace NGame.Platform.Desktop.Graphics.Apis;



public class Mesh(uint vertexArray, uint vertexBuffer, uint indexBuffer)
{
	public uint VertexArray { get; } = vertexArray;
	public uint VertexBuffer { get; } = vertexBuffer;
	public uint IndexBuffer { get; } = indexBuffer;


	public void UpdateBuffer<TData>(
		BufferApi bufferApi,
		ReadOnlySpan<TData> vertices
	) where TData : unmanaged =>
		bufferApi.UpdateBuffer(BufferTarget.Array, VertexBuffer, vertices);


	public void Destroy(LowLevelCalls lowLevelCalls) =>
		lowLevelCalls.DeleteMesh(VertexArray, VertexBuffer, IndexBuffer);
}
