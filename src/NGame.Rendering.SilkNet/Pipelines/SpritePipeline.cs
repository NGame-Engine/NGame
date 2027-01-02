using System.Runtime.InteropServices;
using NGame.Rendering.SilkNet.Apis;
using NGame.Rendering.SilkNet.Graphics;
using Silk.NET.OpenGL;

namespace NGame.Rendering.SilkNet.Pipelines;



internal sealed class SpritePipeline : IRenderPipeline
{
	private const int InitialCapacity = 100;
	private const int PipelineIndex = 0;

	private readonly GlApi _lowLevel;
	private readonly TextureRegistry _textures;
	private readonly uint _vertexArray;
	private readonly uint _vertexBuffer;
	private readonly uint _program;

	private readonly List<SpritePayload> _payloads = [];
	private GpuSprite[] _preparedSprites = new GpuSprite[InitialCapacity];
	private uint[] _preparedTextureIds = new uint[InitialCapacity];
	private ScissorRect?[] _preparedScissors = new ScissorRect?[InitialCapacity];
	private int[] _preparedSlotByPayload = new int[InitialCapacity];
	private int _capacity = InitialCapacity;


	public SpritePipeline(GlApi lowLevel, TextureRegistry textures, GlDialect dialect)
	{
		_lowLevel = lowLevel;
		_textures = textures;

		_vertexArray = lowLevel.GenVertexArray();
		lowLevel.BindVertexArray(_vertexArray);

		_vertexBuffer = lowLevel.CreateBuffer(
			new GpuSprite[InitialCapacity],
			BufferTargetARB.ArrayBuffer,
			BufferUsageARB.DynamicDraw
		);

		var stride = (uint)Marshal.SizeOf<GpuSprite>();
		var transformOffset = (uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.Transform));
		for (var row = 0; row < 4; row++)
		{
			SetupAttribute(
				(uint)row,
				4,
				transformOffset + (uint)(row * sizeof(float) * 4),
				stride
			);
		}

		SetupAttribute(
			4u,
			4,
			(uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.TextureRect)),
			stride
		);
		SetupAttribute(
			5u,
			4,
			(uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.Color)),
			stride
		);
		SetupAttribute(
			6u,
			2,
			(uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.Pivot)),
			stride
		);

		_program = ShaderCompiler.Compile(
			lowLevel,
			dialect,
			"sprite",
			("GlobalBuffer", 0u)
		);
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


	public void Add(RenderList renderList, in SpriteDraw draw)
	{
		var textureId = _textures.ResolveHandle(draw.Texture);
		EnsureCapacity(_payloads.Count + 1);

		var sprite = new GpuSprite
		{
			Transform = draw.Transform,
			TextureRect = draw.TextureRect,
			Color = draw.Color,
			Pivot = draw.Pivot,
		};
		var payloadIndex = _payloads.Count;
		_payloads.Add(new SpritePayload(sprite, textureId, draw.Scissor));

		renderList.BeginPipeline(PipelineIndex);
		renderList.Add(draw.Layer, draw.Depth, textureId, payloadIndex);
	}


	public void Prepare(ReadOnlySpan<RenderItem> items, in RenderView view)
	{
		if (items.Length == 0) return;

		var preparedCount = 0;
		foreach (ref readonly var item in items)
		{
			var payload = _payloads[item.PayloadIndex];
			_preparedSprites[preparedCount] = payload.Sprite;
			_preparedTextureIds[preparedCount] = payload.TextureId;
			_preparedScissors[preparedCount] = payload.Scissor;
			_preparedSlotByPayload[item.PayloadIndex] = preparedCount;
			preparedCount++;
		}

		if (preparedCount == 0) return;

		_lowLevel.BindVertexArray(_vertexArray);
		_lowLevel.SetBufferData(
			_vertexBuffer,
			_preparedSprites.AsSpan(0, preparedCount),
			BufferTargetARB.ArrayBuffer,
			BufferUsageARB.DynamicDraw
		);
	}


	public void DrawRun(ReadOnlySpan<RenderItem> items)
	{
		if (items.Length == 0) return;

		_lowLevel.UseProgram(_program);
		_lowLevel.BindVertexArray(_vertexArray);

		var slot = _preparedSlotByPayload[items[0].PayloadIndex];
		var endSlot = slot + items.Length;

		while (slot < endSlot)
		{
			var textureId = _preparedTextureIds[slot];
			var scissor = _preparedScissors[slot];
			var batchEnd = slot + 1;

			while (
				batchEnd < endSlot &&
				_preparedTextureIds[batchEnd] == textureId &&
				_preparedScissors[batchEnd] == scissor
			)
			{
				batchEnd++;
			}

			_lowLevel.BindTexture(textureId);
			ScissorHelper.Apply(_lowLevel, scissor);
			BindInstanceAttributes(slot);
			_lowLevel.DrawTriangleStripInstanced((uint)(batchEnd - slot));

			slot = batchEnd;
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


	private void BindInstanceAttributes(int startIndex)
	{
		var stride = (uint)Marshal.SizeOf<GpuSprite>();
		var baseOffset = (nint)((nuint)startIndex * stride);
		var transformOffset = (uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.Transform));

		_lowLevel.BindBuffer(BufferTargetARB.ArrayBuffer, _vertexBuffer);

		for (var row = 0; row < 4; row++)
		{
			SetAttributePointer(
				(uint)row,
				4,
				(nint)(transformOffset + (uint)(row * sizeof(float) * 4)) + baseOffset,
				stride
			);
		}

		SetAttributePointer(
			4u,
			4,
			(nint)(uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.TextureRect)) + baseOffset,
			stride
		);
		SetAttributePointer(
			5u,
			4,
			(nint)(uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.Color)) + baseOffset,
			stride
		);
		SetAttributePointer(
			6u,
			2,
			(nint)(uint)Marshal.OffsetOf<GpuSprite>(nameof(GpuSprite.Pivot)) + baseOffset,
			stride
		);
	}


	private void SetAttributePointer(
		uint location,
		int componentCount,
		nint offset,
		uint stride
	) =>
		_lowLevel.SetVertexAttribPointer(
			location,
			componentCount,
			VertexAttribPointerType.Float,
			false,
			stride,
			offset
		);


	private void EnsureCapacity(int capacity)
	{
		if (_capacity >= capacity) return;

		var newCapacity = Math.Max(capacity, _capacity * 2);
		Array.Resize(ref _preparedSprites, newCapacity);
		Array.Resize(ref _preparedTextureIds, newCapacity);
		Array.Resize(ref _preparedScissors, newCapacity);
		Array.Resize(ref _preparedSlotByPayload, newCapacity);
		_capacity = newCapacity;
	}



	private readonly record struct SpritePayload(
		GpuSprite Sprite,
		uint TextureId,
		ScissorRect? Scissor
	);
}
