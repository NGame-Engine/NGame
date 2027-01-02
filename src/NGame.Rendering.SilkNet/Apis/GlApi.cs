using System.Numerics;
using System.Runtime.CompilerServices;
using Silk.NET.OpenGL;

namespace NGame.Rendering.SilkNet.Apis;



internal sealed unsafe class GlApi
{
	public GL Gl { get; }
	public Vector2 ViewportSize { get; private set; }


	public GlApi(Func<string, nint> getProcAddress)
	{
		Gl = GL.GetApi(getProcAddress);
	}


	public string VersionString => Gl.GetStringS(StringName.Version) ?? "";


	public void BindFramebuffer(uint framebuffer) =>
		Gl.BindFramebuffer(FramebufferTarget.Framebuffer, framebuffer);


	public void SetViewport(int width, int height)
	{
		ViewportSize = new Vector2(width, height);
		Gl.Viewport(0, 0, (uint)width, (uint)height);
	}


	public void SetClearColor(Vector4 color) =>
		Gl.ClearColor(color.X, color.Y, color.Z, color.W);


	public void Clear() => Gl.Clear(ClearBufferMask.ColorBufferBit);


	public void PrepareFrameState()
	{
		Gl.Disable(EnableCap.DepthTest);
		Gl.Disable(EnableCap.CullFace);
		Gl.Enable(EnableCap.Blend);
		Gl.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
		SetScissorEnabledStatus(false);
	}


	public void ApplyScissor(int x, int y, uint width, uint height) =>
		Gl.Scissor(x, y, width, height);


	public void SetScissorEnabledStatus(bool isEnabled)
	{
		if (isEnabled) Gl.Enable(EnableCap.ScissorTest);
		else Gl.Disable(EnableCap.ScissorTest);
	}


	public uint GenVertexArray() => Gl.GenVertexArray();
	public void BindVertexArray(uint vertexArray) => Gl.BindVertexArray(vertexArray);
	public void DeleteVertexArray(uint vertexArray) => Gl.DeleteVertexArray(vertexArray);


	public uint CreateBuffer<TData>(
		ReadOnlySpan<TData> data,
		BufferTargetARB target,
		BufferUsageARB usage
	) where TData : unmanaged
	{
		var bufferId = Gl.GenBuffer();
		Gl.BindBuffer(target, bufferId);
		BufferData(target, data, usage);
		return bufferId;
	}


	public void SetBufferData<TData>(
		uint bufferId,
		ReadOnlySpan<TData> data,
		BufferTargetARB target,
		BufferUsageARB usage
	) where TData : unmanaged
	{
		Gl.BindBuffer(target, bufferId);
		BufferData(target, data, usage);
	}


	private void BufferData<TData>(
		BufferTargetARB target,
		ReadOnlySpan<TData> data,
		BufferUsageARB usage
	) where TData : unmanaged =>
		Gl.BufferData(
			target,
			(nuint)(data.Length * Unsafe.SizeOf<TData>()),
			in data.GetPinnableReference(),
			usage
		);


	public void UpdateBuffer<TData>(
		uint bufferId,
		ReadOnlySpan<TData> data,
		BufferTargetARB target
	) where TData : unmanaged
	{
		Gl.BindBuffer(target, bufferId);
		Gl.BufferSubData(
			target,
			0,
			(nuint)(data.Length * Unsafe.SizeOf<TData>()),
			in data.GetPinnableReference()
		);
	}


	public void BindBuffer(BufferTargetARB target, uint bufferId) =>
		Gl.BindBuffer(target, bufferId);


	public void BindBufferBase(BufferTargetARB target, uint index, uint bufferId) =>
		Gl.BindBufferBase(target, index, bufferId);


	public void DeleteBuffer(uint bufferId) => Gl.DeleteBuffer(bufferId);


	public void EnableVertexAttribute(uint index) =>
		Gl.EnableVertexAttribArray(index);


	public void SetVertexAttribDivisor(uint index, uint divisor) =>
		Gl.VertexAttribDivisor(index, divisor);


	public void SetVertexAttribPointer(
		uint index,
		int size,
		VertexAttribPointerType type,
		bool normalized,
		uint stride,
		nint offset
	) =>
		Gl.VertexAttribPointer(
			index,
			size,
			type,
			normalized,
			stride,
			(void*)offset
		);


	public uint CompileShaderSource(ShaderType type, string source)
	{
		var shaderId = Gl.CreateShader(type);
		Gl.ShaderSource(shaderId, source);
		Gl.CompileShader(shaderId);
		return shaderId;
	}


	public string GetShaderError(uint shaderId)
	{
		Gl.GetShader(shaderId, ShaderParameterName.CompileStatus, out int success);
		return success == 0 ? Gl.GetShaderInfoLog(shaderId) : "";
	}


	public void DeleteShader(uint shaderId) => Gl.DeleteShader(shaderId);


	public uint CompileShader(uint vertexShaderId, uint fragmentShaderId)
	{
		var programId = Gl.CreateProgram();
		Gl.AttachShader(programId, vertexShaderId);
		Gl.AttachShader(programId, fragmentShaderId);
		Gl.LinkProgram(programId);

		Gl.DetachShader(programId, vertexShaderId);
		Gl.DetachShader(programId, fragmentShaderId);
		Gl.DeleteShader(vertexShaderId);
		Gl.DeleteShader(fragmentShaderId);

		return programId;
	}


	public string GetProgramError(uint programId)
	{
		Gl.GetProgram(programId, ProgramPropertyARB.LinkStatus, out int success);
		return success == 0 ? Gl.GetProgramInfoLog(programId) : "";
	}


	public int GetUniformLocation(uint programId, string name) =>
		Gl.GetUniformLocation(programId, name);


	public uint GetUniformBlockIndex(uint programId, string name) =>
		Gl.GetUniformBlockIndex(programId, name);


	public void BindUniformBlock(uint programId, uint blockIndex, uint bindingIndex) =>
		Gl.UniformBlockBinding(programId, blockIndex, bindingIndex);


	public void UseProgram(uint handle) => Gl.UseProgram(handle);
	public void DeleteProgram(uint program) => Gl.DeleteProgram(program);


	public void SetUniformInt(int location, int value) => Gl.Uniform1(location, value);


	public void SetUniformMatrix4(int location, Matrix4x4 value) =>
		Gl.UniformMatrix4(location, 1, false, &value.M11);


	public void SetUniformVector2(int location, Vector2 value) =>
		Gl.Uniform2(location, value);


	public uint CreateTexture(
		uint width,
		uint height,
		byte[]? data,
		TextureMinFilter minFilter,
		TextureMagFilter magFilter,
		TextureWrapMode wrapModeS,
		TextureWrapMode wrapModeT
	)
	{
		var handle = Gl.GenTexture();
		Gl.ActiveTexture(TextureUnit.Texture0);
		Gl.BindTexture(TextureTarget.Texture2D, handle);

		fixed (byte* pointer = data)
		{
			Gl.TexImage2D(
				TextureTarget.Texture2D,
				0,
				InternalFormat.Rgba8,
				width,
				height,
				0,
				PixelFormat.Rgba,
				PixelType.UnsignedByte,
				pointer
			);
		}

		Gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)minFilter);
		Gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)magFilter);
		Gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)wrapModeS);
		Gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)wrapModeT);

		return handle;
	}


	public void GenerateMipmap()
	{
		Gl.ActiveTexture(TextureUnit.Texture0);
		Gl.GenerateMipmap(TextureTarget.Texture2D);
	}


	public void BindTexture(uint textureId)
	{
		Gl.ActiveTexture(TextureUnit.Texture0);
		Gl.BindTexture(TextureTarget.Texture2D, textureId);
	}


	public void UpdateTextureData(
		uint handle,
		int x,
		int y,
		uint width,
		uint height,
		byte[] data
	)
	{
		Gl.BindTexture(TextureTarget.Texture2D, handle);

		fixed (byte* pointer = data)
		{
			Gl.TexSubImage2D(
				TextureTarget.Texture2D,
				0,
				x,
				y,
				width,
				height,
				PixelFormat.Rgba,
				PixelType.UnsignedByte,
				pointer
			);
		}
	}


	public void DeleteTextures(ReadOnlySpan<uint> textureHandles) =>
		Gl.DeleteTextures(textureHandles);


	public void DrawTriangles(uint count, nint indexOffset) =>
		Gl.DrawElements(
			PrimitiveType.Triangles,
			count,
			DrawElementsType.UnsignedInt,
			(void*)indexOffset
		);


	public void DrawTriangleStripInstanced(uint instanceCount) =>
		Gl.DrawArraysInstanced(
			PrimitiveType.TriangleStrip,
			0,
			4,
			instanceCount
		);
}
