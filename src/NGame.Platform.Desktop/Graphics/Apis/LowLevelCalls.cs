using System.Numerics;
using System.Runtime.CompilerServices;
using NGame.Engine;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



internal class LowLevelCalls(GL gl)
{
	public Vector2 ViewportSize { get; private set; }

	public void SetViewPort(IntVector2 size)
	{
		ViewportSize = new Vector2(size.X, size.Y);
		gl.Viewport(0, 0, (uint)size.X, (uint)size.Y);
	}

	public void ClearScreen() => gl.Clear(ClearBufferMask.ColorBufferBit);


	#region Scissor

	public void ApplyScissor(int x, int y, uint width, uint height) =>
		gl.Scissor(x, y, width, height);


	public void SetScissorEnabledStatus(bool isEnabled)
	{
		if (isEnabled) gl.Enable(EnableCap.ScissorTest);
		else gl.Disable(EnableCap.ScissorTest);
	}

	#endregion


	#region Blending

	public void EnableDefaultBlending()
	{
		gl.Enable(EnableCap.Blend);
		gl.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
	}

	#endregion


	#region VertexArrays

	public uint GenVertexArray() => gl.GenVertexArray();
	public void BindVertexArray(uint vertexArray) => gl.BindVertexArray(vertexArray);


	public void DeleteVertexArray(uint vertexArray) => gl.DeleteVertexArray(vertexArray);

	#endregion


	#region Buffers

	public uint CreateBuffer<TData>(
		ReadOnlySpan<TData> data,
		BufferTargetARB bufferTargetArb,
		BufferUsageARB bufferUsageArb
	) where TData : unmanaged
	{
		var bufferId = gl.GenBuffer();
		gl.BindBuffer(bufferTargetArb, bufferId);

		gl.BufferData(
			bufferTargetArb,
			(nuint)((data.Length) * Unsafe.SizeOf<TData>()),
			in data.GetPinnableReference(),
			bufferUsageArb
		);

		return bufferId;
	}


	public void SetBufferData<TData>(
		uint bufferId,
		ReadOnlySpan<TData> data,
		BufferTargetARB bufferTargetArb,
		BufferUsageARB bufferUsageArb
	) where TData : unmanaged
	{
		gl.BindBuffer(bufferTargetArb, bufferId);

		gl.BufferData(
			bufferTargetArb,
			(nuint)((data.Length) * Unsafe.SizeOf<TData>()),
			in data.GetPinnableReference(),
			bufferUsageArb
		);
	}


	public void UpdateBuffer<TData>(
		uint bufferId,
		in ReadOnlySpan<TData> data,
		BufferTargetARB bufferTargetArb
	) where TData : unmanaged
	{
		gl.BindBuffer(bufferTargetArb, bufferId);
		gl.BufferSubData(
			bufferTargetArb,
			0,
			(nuint)((data.Length) * Unsafe.SizeOf<TData>()),
			in data.GetPinnableReference()
		);
	}


	public void BindBuffer(BufferTargetARB target, uint bufferId) =>
		gl.BindBuffer(target, bufferId);


	public void BindBufferBase(BufferTargetARB targetArb, uint index, uint handle) =>
		gl.BindBufferBase(targetArb, index, handle);


	public void BindVertexBuffer(
		uint bindingIndex,
		uint bufferId,
		nint offset,
		uint stride
	) =>
		gl.BindVertexBuffer(bindingIndex, bufferId, offset, stride);


	public void DeleteBuffer(uint bufferId) => gl.DeleteBuffer(bufferId);

	#endregion


	#region Shaders

	public uint CompileShaderSource(ShaderType shaderType, string source)
	{
		var shaderId = gl.CreateShader(shaderType);
		gl.ShaderSource(shaderId, source);
		gl.CompileShader(shaderId);
		return shaderId;
	}


	public string GetShaderError(uint shaderId)
	{
		gl.GetShader(shaderId, ShaderParameterName.CompileStatus, out int success);
		return success == 0 ? gl.GetShaderInfoLog(shaderId) : "";
	}


	public void DeleteShader(uint shaderId) => gl.DeleteShader(shaderId);


	public uint CompileShader(uint vertexShaderId, uint fragmentShaderId)
	{
		uint programId = gl.CreateProgram();
		gl.AttachShader(programId, vertexShaderId);
		gl.AttachShader(programId, fragmentShaderId);
		gl.LinkProgram(programId);

		gl.DetachShader(programId, vertexShaderId);
		gl.DetachShader(programId, fragmentShaderId);
		gl.DeleteShader(vertexShaderId);
		gl.DeleteShader(fragmentShaderId);

		return programId;
	}


	public string GetProgramError(uint programId)
	{
		gl.GetProgram(programId, ProgramPropertyARB.LinkStatus, out int success);
		return success == 0 ? gl.GetProgramInfoLog(programId) : "";
	}


	public int GetUniformLocation(uint programId, string name) =>
		gl.GetUniformLocation(programId, name);


	public void UseProgram(uint handle) => gl.UseProgram(handle);
	public void DeleteProgram(uint program) => gl.DeleteProgram(program);

	#endregion


	#region Textures

	public uint CreateTexture(
		uint width,
		uint height,
		byte[]? data,
		int minFilter,
		int magFilter,
		int wrapModeS,
		int wrapModeT
	)
	{
		var handle = gl.GenTexture();
		gl.ActiveTexture(TextureUnit.Texture0);
		gl.BindTexture(TextureTarget.Texture2D, handle);

		gl.TexImage2D(
			TextureTarget.Texture2D,
			0,
			InternalFormat.Rgba8,
			width,
			height,
			0,
			PixelFormat.Rgba,
			PixelType.UnsignedByte,
			data
		);

		gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, minFilter);
		gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, magFilter);
		gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, wrapModeS);
		gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, wrapModeT);

		return handle;
	}


	public void GenerateMipmap()
	{
		gl.ActiveTexture(TextureUnit.Texture0);
		gl.GenerateMipmap(TextureTarget.Texture2D);
	}


	public void BindTexture(uint textureId)
	{
		gl.ActiveTexture(TextureUnit.Texture0);
		gl.BindTexture(TextureTarget.Texture2D, textureId);
	}


	public unsafe void UpdateTextureData(
		uint handle,
		int x,
		int y,
		uint width,
		uint height,
		byte[] data
	)
	{
		gl.BindTexture(TextureTarget.Texture2D, handle);

		fixed (byte* ptr = data)
		{
			gl.TexSubImage2D(
				TextureTarget.Texture2D,
				0,
				x, y,
				width, height,
				PixelFormat.Rgba,
				PixelType.UnsignedByte,
				ptr
			);
		}
	}


	public void DeleteTextures(ReadOnlySpan<uint> textureHandles) =>
		gl.DeleteTextures(textureHandles);

	#endregion


	#region Quads

	public unsafe void PrepareQuadShader(uint program, int location, Matrix4x4 projection)
	{
		gl.UseProgram(program);
		gl.UniformMatrix4(location, 1, false, (float*)&projection);
	}


	public unsafe void SetUniformMatrix4(int location, Matrix4x4 value) =>
		gl.UniformMatrix4(location, 1, false, (float*)&value);


	public void SetUniformInt(int location, int value) => gl.Uniform1(location, value);

	#endregion


	#region Draw

	public unsafe void DrawTriangles(uint count) => DrawTriangles(count, 0);


	public unsafe void DrawTriangles(uint count, nint indexOffset)
	{
		var elementSize = sizeof(uint);
		var start = indexOffset / elementSize;
		gl.DrawElements(
			PrimitiveType.Triangles,
			count,
			DrawElementsType.UnsignedInt,
			(byte*)start
		);
	}


	public void DrawTrianglesInstanced(int first, uint count, uint instanceCount) =>
		gl.DrawArraysInstanced(
			PrimitiveType.TriangleStrip,
			first,
			count,
			instanceCount
		);

	#endregion
}
