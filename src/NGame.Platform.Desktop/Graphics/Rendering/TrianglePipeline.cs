using System.Numerics;
using System.Runtime.InteropServices;
using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Rendering;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Rendering;



internal sealed class TrianglePipeline(
		LowLevelCalls lowLevelCalls,
		uint vertexArray,
		uint vertexBuffer,
		uint indexBuffer,
		uint program,
		int projectionLocation,
		int transformLocation,
		uint whiteTexture,
		GlobalDataBuffer globalDataBuffer
) : IRenderPipeline
{
	private const int InitialCapacity = 1024;

	private readonly List<TrianglePayload> _payloads = [];
	private PreparedDraw[] _prepared = new PreparedDraw[InitialCapacity];
	private RenderVertex[] _vertices = new RenderVertex[InitialCapacity];
	private uint[] _indices = new uint[InitialCapacity];
	private int _vertexCount;
	private int _indexCount;


	public void Collect(RenderList renderList)
	{
		_payloads.Clear();
		_vertexCount = 0;
		_indexCount = 0;
	}


	public void Add(RenderList renderList, in TriangleDraw draw)
	{
		if (draw.Vertices.Length < 3) return;

		var payloadIndex = _payloads.Count;
		_payloads.Add(new TrianglePayload(draw));
		renderList.Add(draw.Layer, draw.Depth, 0u, payloadIndex);
	}


	public void Prepare(ReadOnlySpan<RenderItem> items)
	{
		_vertexCount = 0;
		_indexCount = 0;

		foreach (ref readonly var item in items)
		{
			var draw = _payloads[item.PayloadIndex].Draw;
			var vertexStart = _vertexCount;

			EnsureCapacity(_vertexCount + draw.Vertices.Length, _indexCount + GetIndexCount(draw));
			draw.Vertices.Span.CopyTo(_vertices.AsSpan(vertexStart));
			_vertexCount += draw.Vertices.Length;

			var indexStart = _indexCount;
			if (draw.Indices.IsEmpty)
			{
				for (var index = 0; index < draw.Vertices.Length; index++)
				{
					_indices[_indexCount++] = (uint)(vertexStart + index);
				}
			}
			else
			{
				foreach (var index in draw.Indices.Span)
				{
					_indices[_indexCount++] = (uint)(vertexStart + (int)index);
				}
			}

			EnsurePreparedCapacity(item.PayloadIndex + 1);
			_prepared[item.PayloadIndex] = new PreparedDraw(
					indexStart,
					_indexCount - indexStart,
					draw.Texture,
					draw.Space,
					draw.Transform,
					draw.Scissor
			);
		}

		if (_vertexCount == 0) return;

		lowLevelCalls.SetBufferData(
				vertexBuffer,
				_vertices.AsSpan(0, _vertexCount),
				BufferTargetARB.ArrayBuffer,
				BufferUsageARB.DynamicDraw
		);
		lowLevelCalls.SetBufferData(
				indexBuffer,
				_indices.AsSpan(0, _indexCount),
				BufferTargetARB.ElementArrayBuffer,
				BufferUsageARB.DynamicDraw
		);
	}


	public void DrawRun(ReadOnlySpan<RenderItem> items)
	{
		if (items.Length == 0) return;

		lowLevelCalls.EnableDefaultBlending();
		lowLevelCalls.UseProgram(program);
		lowLevelCalls.BindVertexArray(vertexArray);
		lowLevelCalls.BindVertexBuffer(
				0u,
				vertexBuffer,
				0,
				(uint)Marshal.SizeOf<RenderVertex>()
		);
		lowLevelCalls.BindBuffer(BufferTargetARB.ElementArrayBuffer, indexBuffer);

		var viewport = lowLevelCalls.ViewportSize;
		var screenProjection = Matrix4x4.CreateOrthographicOffCenter(
				0,
				viewport.X,
				viewport.Y,
				0,
				-1,
				1
		);

		foreach (ref readonly var item in items)
		{
			var prepared = _prepared[item.PayloadIndex];
			if (prepared.IndexCount == 0) continue;

			var projection = prepared.Space == RenderSpace.Screen
					? screenProjection
					: globalDataBuffer.CameraViewProjection;
			lowLevelCalls.SetUniformMatrix4(projectionLocation, projection);
			lowLevelCalls.SetUniformMatrix4(transformLocation, prepared.Transform);

			var textureHandle = prepared.Texture switch
			{
				DesktopTexture2D desktopTexture => desktopTexture.Key.Handle,
				null => whiteTexture,
				_ => throw new InvalidOperationException(
						"Texture was not created by this platform."
				),
			};
			lowLevelCalls.BindTexture(textureHandle);

			if (prepared.Scissor is { } scissor)
			{
				var y = (int)viewport.Y - (scissor.Y + scissor.Height);
				lowLevelCalls.SetScissorEnabledStatus(true);
				lowLevelCalls.ApplyScissor(
						scissor.X,
						y,
						(uint)Math.Max(0, scissor.Width),
						(uint)Math.Max(0, scissor.Height)
				);
			}
			else
			{
				lowLevelCalls.SetScissorEnabledStatus(false);
			}

			lowLevelCalls.DrawTriangles(
					(uint)prepared.IndexCount,
					(nint)(prepared.IndexStart * sizeof(uint))
			);
		}

		lowLevelCalls.SetScissorEnabledStatus(false);
	}


	public void Destroy()
	{
		lowLevelCalls.SetScissorEnabledStatus(false);
		lowLevelCalls.DeleteVertexArray(vertexArray);
		lowLevelCalls.DeleteBuffer(vertexBuffer);
		lowLevelCalls.DeleteBuffer(indexBuffer);
		lowLevelCalls.DeleteProgram(program);
		lowLevelCalls.DeleteTextures([whiteTexture]);
	}


	private static int GetIndexCount(in TriangleDraw draw) =>
			draw.Indices.IsEmpty ? draw.Vertices.Length : draw.Indices.Length;


	private void EnsureCapacity(int vertexCapacity, int indexCapacity)
	{
		if (_vertices.Length < vertexCapacity)
		{
			Array.Resize(
					ref _vertices,
					Math.Max(vertexCapacity, _vertices.Length * 2)
			);
		}

		if (_indices.Length < indexCapacity)
		{
			Array.Resize(
					ref _indices,
					Math.Max(indexCapacity, _indices.Length * 2)
			);
		}
	}


	private void EnsurePreparedCapacity(int capacity)
	{
		if (_prepared.Length >= capacity) return;

		Array.Resize(
				ref _prepared,
				Math.Max(capacity, _prepared.Length * 2)
		);
	}



	private readonly record struct TrianglePayload(TriangleDraw Draw);



	private readonly record struct PreparedDraw(
			int IndexStart,
			int IndexCount,
			ITexture2D? Texture,
			RenderSpace Space,
			Matrix4x4 Transform,
			ScissorRect? Scissor
	);
}
