using System.Drawing;
using System.Numerics;
using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics.Apis;



public interface IGraphicsApi
{
	void SetViewPort(Rectangle rectangle);

	void ClearScreen();


	void EnableScissor();
	void DisableScissor();
	void Scissor(int x, int y, int width, int height);


	void EnableBlend();


	uint CompileShader(string vertexSource, string fragmentSource);
	int GetUniformLocation(uint programId, string name);
	void UseProgram(uint shaderId);
	void Uniform(int id, int value);
	void UniformMatrix4(int location, Matrix4x4 matrix);
	void DeleteProgram(uint id);


	uint GenVertexArray();
	void BindVertexArray(uint id);
	void DefineVertexAttributesF(IList<int> sizes);
	void DeleteVertexArray(uint id);


	uint CreateBuffer<TData>(
		BufferTarget target,
		IList<TData> data,
		BufferUsage usage = BufferUsage.DynamicDraw
	) where TData : unmanaged;


	void SetBufferData<TData>(
		BufferTarget bufferTarget,
		uint bufferId,
		ReadOnlySpan<TData> data,
		BufferUsage usage = BufferUsage.DynamicDraw
	) where TData : unmanaged;


	void UpdateBuffer<TData>(
		BufferTarget bufferTarget,
		uint bufferId,
		ReadOnlySpan<TData> data
	) where TData : unmanaged;


	void UseBuffer(BufferTarget bufferTarget, uint bufferId, uint index = 0u);
	void DeleteBuffer(uint id);


	uint CreateTexture(int width, int height, ReadOnlySpan<byte> data);
	void UpdateTextureData(uint handle, Rectangle bounds, byte[] data);
	void BindTexture(uint textureId);
	void SetFilters(uint textureId, SamplerFilter min, SamplerFilter max);
	void SetWrapMode(uint textureId, WrapMode modeS, WrapMode modeT);
	void GenerateMipmap();
	void DeleteTexture(uint textureId);


	void DrawTriangleElements(int count);
	void DrawTrianglesInstanced(uint count, uint instanceCount);
}
