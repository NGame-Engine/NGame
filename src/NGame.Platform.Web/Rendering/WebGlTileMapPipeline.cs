using System.Numerics;
using NGame.Rendering;

namespace NGame.Platform.Web.Rendering;



internal sealed class WebGlTileMapPipeline(WebGlTextureRegistry textures) : IRenderPipeline
{
	private const int InitialCapacity = 64;
	private const int InitialTileCapacity = 256;
	private const int PipelineIndex = 1;

	private readonly List<TileMapPayload> _payloads = [];
	private WebGlTileMap[] _prepared = new WebGlTileMap[InitialCapacity];
	private int[] _preparedSlotByPayload = new int[InitialCapacity];
	private WebGlTile[] _tiles = new WebGlTile[InitialTileCapacity];
	private int _capacity = InitialCapacity;
	private int _tileCount;


	public void BeginFrame()
	{
		_payloads.Clear();
		_tileCount = 0;
	}


	public void Add(WebRenderList renderList, in TileMapDraw draw)
	{
		if (draw.Tiles.IsEmpty) return;

		if (draw.RectangleSize.X <= 0f || draw.RectangleSize.Y <= 0f)
		{
			throw new ArgumentOutOfRangeException(
				nameof(draw),
				"Tile size must be positive."
			);
		}

		var textureId = textures.ResolveHandle(draw.Texture);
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


	public void Prepare(
		ReadOnlySpan<WebRenderItem> items,
		Vector2 viewportSize,
		Matrix4x4 cameraViewProjection
	)
	{
		if (items.Length == 0) return;

		_tileCount = 0;
		var preparedCount = 0;

		foreach (ref readonly var item in items)
		{
			var payload = _payloads[item.PayloadIndex];
			var tiles = payload.Draw.Tiles.Span;
			var tileOffset = _tileCount;
			EnsureTileCapacity(_tileCount + tiles.Length);

			var inverseTextureSize = new Vector2(
				1f / payload.TextureSize.X,
				1f / payload.TextureSize.Y
			);

			foreach (var tile in tiles)
			{
				_tiles[_tileCount++] = new WebGlTile
				{
					Position = tile.GridPosition,
					Uv = tile.UvPosition * inverseTextureSize,
				};
			}

			var scissor = payload.Draw.Scissor;
			_preparedSlotByPayload[item.PayloadIndex] = preparedCount;
			_prepared[preparedCount++] = new WebGlTileMap
			{
				Texture = payload.TextureId,
				Transform = payload.Draw.Transform,
				UvSize = payload.Draw.RectangleSize * inverseTextureSize,
				HalfTexel = new Vector2(0.5f) * inverseTextureSize,
				TileOffset = tileOffset,
				TileCount = tiles.Length,
				ScissorX = scissor?.X ?? 0,
				ScissorY = scissor?.Y ?? 0,
				ScissorWidth = scissor?.Width ?? 0,
				ScissorHeight = scissor?.Height ?? 0,
				HasScissor = scissor.HasValue ? 1 : 0,
			};
		}
	}


	public unsafe void DrawRun(ReadOnlySpan<WebRenderItem> items)
	{
		if (items.Length == 0 || _tileCount == 0) return;

		var slot = _preparedSlotByPayload[items[0].PayloadIndex];
		fixed (WebGlTileMap* maps = &_prepared[slot])
		fixed (WebGlTile* tiles = _tiles)
		{
			WebGlNative.ng_webgl_draw_tilemaps(
				maps,
				items.Length,
				tiles,
				_tileCount
			);
		}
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
}
