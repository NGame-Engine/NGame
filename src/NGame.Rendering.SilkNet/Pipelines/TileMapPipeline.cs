using System.Numerics;
using System.Runtime.InteropServices;
using NGame.Rendering.SilkNet.Apis;
using NGame.Rendering.SilkNet.Graphics;
using Silk.NET.OpenGL;

namespace NGame.Rendering.SilkNet.Pipelines;



internal sealed class TileMapPipeline : IRenderPipeline
{
	private const int InitialCapacity = 64;
	private const int InitialTileCapacity = 256;
	private const int PipelineIndex = 1;

	private readonly GlApi _lowLevel;
	private readonly TextureRegistry _textures;
	private readonly uint _vertexArray;
	private readonly uint _vertexBuffer;
	private readonly uint _program;
	private readonly int _mapTransformLocation;
	private readonly int _uvSizeLocation;
	private readonly int _halfTexelLocation;

	private readonly List<TileMapPayload> _payloads = [];
	private PreparedTileMap[] _prepared = new PreparedTileMap[InitialCapacity];
	private int[] _preparedSlotByPayload = new int[InitialCapacity];
	private GpuTile[] _tiles = new GpuTile[InitialTileCapacity];
	private int _capacity = InitialCapacity;


	public TileMapPipeline(GlApi lowLevel, TextureRegistry textures, GlDialect dialect)
	{
		_lowLevel = lowLevel;
		_textures = textures;

		_vertexArray = lowLevel.GenVertexArray();
		lowLevel.BindVertexArray(_vertexArray);

		_vertexBuffer = lowLevel.CreateBuffer(
			new GpuTile[InitialTileCapacity],
			BufferTargetARB.ArrayBuffer,
			BufferUsageARB.DynamicDraw
		);

		var stride = (uint)Marshal.SizeOf<GpuTile>();
		SetupAttribute(0u, 2, 0u, stride);
		SetupAttribute(
			1u,
			2,
			(uint)Marshal.OffsetOf<GpuTile>(nameof(GpuTile.UV)),
			stride
		);

		_program = ShaderCompiler.Compile(
			lowLevel,
			dialect,
			"tilemap",
			("GlobalBuffer", 0u)
		);
		_mapTransformLocation = lowLevel.GetUniformLocation(_program, "uMapTransform");
		_uvSizeLocation = lowLevel.GetUniformLocation(_program, "uUvSize");
		_halfTexelLocation = lowLevel.GetUniformLocation(_program, "uHalfTexel");
	}


	private void SetupAttribute(uint location, int componentCount, uint offset, uint stride)
	{
		_lowLevel.EnableVertexAttribute(location);
		_lowLevel.SetVertexAttribPointer(
			location,
			componentCount,
			VertexAttribPointerType.Float,
			false,
			stride,
			(nint)offset
		);
		_lowLevel.SetVertexAttribDivisor(location, 1u);
	}


	public void BeginFrame()
	{
		_payloads.Clear();
	}


	public void Add(RenderList renderList, in TileMapDraw draw)
	{
		if (draw.Tiles.IsEmpty) return;

		if (draw.RectangleSize.X <= 0f || draw.RectangleSize.Y <= 0f)
		{
			throw new ArgumentOutOfRangeException(
				nameof(draw),
				"Tile size must be positive."
			);
		}

		var textureId = _textures.ResolveHandle(draw.Texture);
		EnsureCapacity(_payloads.Count + 1);

		var payloadIndex = _payloads.Count;
		_payloads.Add(new TileMapPayload(
			draw,
			textureId,
			new Vector2(draw.Texture.Width, draw.Texture.Height)
		));

		renderList.BeginPipeline(PipelineIndex);
		renderList.Add(draw.Layer, draw.Depth, textureId, payloadIndex);
	}


	public void Prepare(ReadOnlySpan<RenderItem> items, in RenderView view)
	{
		if (items.Length == 0) return;

		var tileCount = 0;
		var preparedCount = 0;

		foreach (ref readonly var item in items)
		{
			var payload = _payloads[item.PayloadIndex];
			var tiles = payload.Draw.Tiles.Span;
			var tileOffset = tileCount;
			EnsureTileCapacity(tileCount + tiles.Length);

			var inverseTextureSize = new Vector2(
				1f / payload.TextureSize.X,
				1f / payload.TextureSize.Y
			);

			foreach (var tile in tiles)
			{
				_tiles[tileCount++] = new GpuTile
				{
					Position = tile.GridPosition,
					UV = tile.UvPosition * inverseTextureSize,
				};
			}

			_preparedSlotByPayload[item.PayloadIndex] = preparedCount;
			_prepared[preparedCount++] = new PreparedTileMap(
				tileOffset,
				tiles.Length,
				payload.TextureId,
				payload.Draw.Transform,
				payload.Draw.RectangleSize * inverseTextureSize,
				new Vector2(0.5f) * inverseTextureSize,
				payload.Draw.Scissor
			);
		}

		if (tileCount == 0) return;

		_lowLevel.BindVertexArray(_vertexArray);
		_lowLevel.SetBufferData(
			_vertexBuffer,
			_tiles.AsSpan(0, tileCount),
			BufferTargetARB.ArrayBuffer,
			BufferUsageARB.DynamicDraw
		);
	}


	public void DrawRun(ReadOnlySpan<RenderItem> items)
	{
		if (items.Length == 0) return;

		_lowLevel.UseProgram(_program);
		_lowLevel.BindVertexArray(_vertexArray);

		foreach (ref readonly var item in items)
		{
			var prepared = _prepared[_preparedSlotByPayload[item.PayloadIndex]];
			if (prepared.TileCount == 0) continue;

			_lowLevel.BindTexture(prepared.TextureId);
			_lowLevel.SetUniformMatrix4(_mapTransformLocation, prepared.Transform);
			_lowLevel.SetUniformVector2(_uvSizeLocation, prepared.UvSize);
			_lowLevel.SetUniformVector2(_halfTexelLocation, prepared.HalfTexel);
			BindTileAttributes(prepared.TileOffset);
			ScissorHelper.Apply(_lowLevel, prepared.Scissor);
			_lowLevel.DrawTriangleStripInstanced((uint)prepared.TileCount);
		}

		_lowLevel.SetScissorEnabledStatus(false);
	}


	public void Destroy()
	{
		_lowLevel.SetScissorEnabledStatus(false);
		_lowLevel.DeleteVertexArray(_vertexArray);
		_lowLevel.DeleteBuffer(_vertexBuffer);
		_lowLevel.DeleteProgram(_program);
	}


	private void BindTileAttributes(int tileOffset)
	{
		var stride = (uint)Marshal.SizeOf<GpuTile>();
		var baseOffset = (nint)((nuint)tileOffset * stride);
		_lowLevel.BindBuffer(BufferTargetARB.ArrayBuffer, _vertexBuffer);
		_lowLevel.SetVertexAttribPointer(
			0u,
			2,
			VertexAttribPointerType.Float,
			false,
			stride,
			baseOffset
		);
		_lowLevel.SetVertexAttribPointer(
			1u,
			2,
			VertexAttribPointerType.Float,
			false,
			stride,
			baseOffset + (nint)Marshal.OffsetOf<GpuTile>(nameof(GpuTile.UV))
		);
	}


	private void EnsureCapacity(int capacity)
	{
		if (_capacity >= capacity) return;

		var newCapacity = Math.Max(capacity, _capacity * 2);
		Array.Resize(ref _prepared, newCapacity);
		Array.Resize(ref _preparedSlotByPayload, newCapacity);
		_capacity = newCapacity;
	}


	private void EnsureTileCapacity(int capacity)
	{
		if (_tiles.Length >= capacity) return;

		Array.Resize(ref _tiles, Math.Max(capacity, _tiles.Length * 2));
	}



	private readonly record struct TileMapPayload(
		TileMapDraw Draw,
		uint TextureId,
		Vector2 TextureSize
	);



	private readonly record struct PreparedTileMap(
		int TileOffset,
		int TileCount,
		uint TextureId,
		Matrix4x4 Transform,
		Vector2 UvSize,
		Vector2 HalfTexel,
		ScissorRect? Scissor
	);
}
