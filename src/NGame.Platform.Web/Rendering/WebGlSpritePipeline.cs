using System.Numerics;
using NGame.Rendering;

namespace NGame.Platform.Web.Rendering;



internal sealed class WebGlSpritePipeline(WebGlTextureRegistry textures) : IRenderPipeline
{
	private const int InitialCapacity = 100;
	private const int PipelineIndex = 0;

	private readonly List<WebGlSprite> _sprites = [];
	private WebGlSprite[] _prepared = new WebGlSprite[InitialCapacity];
	private int[] _preparedSlotByPayload = new int[InitialCapacity];
	private int _capacity = InitialCapacity;


	public void BeginFrame() => _sprites.Clear();


	public void Add(WebRenderList renderList, in SpriteDraw draw)
	{
		var textureId = textures.ResolveHandle(draw.Texture);
		EnsureCapacity(_sprites.Count + 1);

		var scissor = draw.Scissor;
		var sprite = new WebGlSprite
		{
			Transform = draw.Transform,
			TextureRect = draw.TextureRect,
			Color = draw.Color,
			Pivot = draw.Pivot,
			Texture = textureId,
			ScissorX = scissor?.X ?? 0,
			ScissorY = scissor?.Y ?? 0,
			ScissorWidth = scissor?.Width ?? 0,
			ScissorHeight = scissor?.Height ?? 0,
			HasScissor = scissor.HasValue ? 1 : 0,
		};

		var payloadIndex = _sprites.Count;
		_sprites.Add(sprite);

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

		var preparedCount = 0;
		foreach (ref readonly var item in items)
		{
			_prepared[preparedCount] = _sprites[item.PayloadIndex];
			_preparedSlotByPayload[item.PayloadIndex] = preparedCount;
			preparedCount++;
		}
	}


	public unsafe void DrawRun(ReadOnlySpan<WebRenderItem> items)
	{
		if (items.Length == 0) return;

		var slot = _preparedSlotByPayload[items[0].PayloadIndex];
		fixed (WebGlSprite* pointer = &_prepared[slot])
		{
			WebGlNative.ng_webgl_draw_sprites(pointer, items.Length);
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
}
