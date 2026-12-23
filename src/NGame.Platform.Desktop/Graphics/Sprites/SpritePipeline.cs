using System.Numerics;
using NGame.Ecs;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Platform.Desktop.Graphics.Rendering;

namespace NGame.Platform.Desktop.Graphics.Sprites;



internal class SpritePipeline(
	GlobalDataBuffer globalDataBuffer,
	IEcs ecs,
	LowLevelCalls lowLevelCalls,
	uint vertexArray,
	GlVertexBuffer vertexBuffer,
	AtlasBuffer atlasBuffer,
	uint program
) : IComponentChangeListener<SpriteRenderer>, IRenderPipeline
{
	internal const int InitialCapacity = 100;

	private readonly Dictionary<Guid, SpriteMaterial> _materials = [];
	private SpritePayload[] _payloads = new SpritePayload[InitialCapacity];
	private GpuSprite[] _preparedSprites = new GpuSprite[InitialCapacity];
	private uint[] _preparedTextureIds = new uint[InitialCapacity];
	private int[] _preparedSlotByPayload = new int[InitialCapacity];
	private int _payloadCount;
	private int _capacity = InitialCapacity;
	private bool _capacityHasChanged;


	public void Add(Guid entityId, SpriteRenderer component) =>
		_materials[entityId] = ResolveMaterial(entityId, component);


	public void Remove(Guid entityId, SpriteRenderer component) =>
		_materials.Remove(entityId);


	public void Collect(RenderList renderList)
	{
		_payloadCount = 0;

		var query = new CollectSprites(this, renderList);
		query.SetFrameData(
			globalDataBuffer.CameraView,
			globalDataBuffer.CameraFrustum
		);
		ecs.Execute<CollectSprites, Transform, SpriteRenderer>(ref query);
	}


	public void Prepare(ReadOnlySpan<RenderItem> items)
	{
		if (_capacityHasChanged)
		{
			vertexBuffer.SetBufferData(new GpuSprite[_capacity]);
			_capacityHasChanged = false;
		}

		var preparedCount = 0;
		foreach (ref readonly var item in items)
		{
			var payload = _payloads[item.PayloadIndex];
			_preparedSprites[preparedCount] = payload.Sprite;
			_preparedTextureIds[preparedCount] = payload.TextureId;
			_preparedSlotByPayload[item.PayloadIndex] = preparedCount;
			preparedCount++;
		}

		if (preparedCount == 0) return;

		vertexBuffer.UpdateData(_preparedSprites.AsSpan(0, preparedCount));
	}


	public void DrawRun(ReadOnlySpan<RenderItem> items)
	{
		if (items.Length == 0) return;

		var slot = _preparedSlotByPayload[items[0].PayloadIndex];
		var endSlot = slot + items.Length;

		lowLevelCalls.EnableDefaultBlending();
		lowLevelCalls.BindVertexArray(vertexArray);
		lowLevelCalls.UseProgram(program);
		atlasBuffer.BindBufferBase();

		while (slot < endSlot)
		{
			var textureId = _preparedTextureIds[slot];
			var batchStart = slot;
			slot++;

			while (
				slot < endSlot &&
				_preparedTextureIds[slot] == textureId
			)
			{
				slot++;
			}

			DrawSprites(textureId, batchStart, slot - batchStart);
		}
	}


	public void Destroy()
	{
		vertexBuffer.Delete();
		lowLevelCalls.DeleteVertexArray(vertexArray);
		lowLevelCalls.DeleteProgram(program);
		atlasBuffer.Delete();
	}


	private SpriteMaterial ResolveMaterial(Guid entityId, SpriteRenderer component)
	{
		var textureAtlas =
			component.TextureAtlas
			?? throw new InvalidOperationException(
				$"SpriteRenderer on entity '{entityId}' has no TextureAtlas"
			);

		var atlasId = textureAtlas.Id;

		if (!atlasBuffer.AtlasIsLoaded(atlasId)) atlasBuffer.LoadAtlas(textureAtlas);

		var textureId = atlasBuffer.GetTextureId(textureAtlas);
		var rectangleId = atlasBuffer.GetRectangleId(atlasId, component.SpriteName);

		return new SpriteMaterial
		{
			TextureId = textureId,
			RectangleId = rectangleId,
			Pivot = component.Pivot,
		};
	}


	private int GetLayer(Guid entityId) =>
		ecs.GetOptionalComponent<RenderLayer>(entityId).Layer;


	private int AddPayload(
		in SpriteRenderer renderer,
		in SpriteMaterial material,
		in Matrix4x4 matrix
	)
	{
		EnsureCapacity(_payloadCount + 1);

		var sprite = new GpuSprite
		{
			Color = (Vector4)renderer.Color / 255f,
			RectangleId = material.RectangleId,
			Pivot = material.Pivot,
			Transform = matrix,
		};

		_payloads[_payloadCount] = new SpritePayload(sprite, material.TextureId);
		return _payloadCount++;
	}


	private void EnsureCapacity(int capacity)
	{
		if (_capacity >= capacity) return;

		var newCapacity = Math.Max(capacity, _capacity * 2);
		Array.Resize(ref _payloads, newCapacity);
		Array.Resize(ref _preparedSprites, newCapacity);
		Array.Resize(ref _preparedTextureIds, newCapacity);
		Array.Resize(ref _preparedSlotByPayload, newCapacity);
		_capacity = newCapacity;
		_capacityHasChanged = true;
	}


	private void DrawSprites(uint textureId, int startIndex, int spriteSetLength)
	{
		lowLevelCalls.BindTexture(textureId);
		vertexBuffer.BindVertexBuffer(startIndex);

		lowLevelCalls.DrawTrianglesInstanced(0, 4u, (uint)spriteSetLength);
	}



	private readonly record struct SpritePayload(
		GpuSprite Sprite,
		uint TextureId
	);



	private sealed class CollectSprites(
		SpritePipeline pipeline,
		RenderList renderList
	) : IQuery<Transform, SpriteRenderer>
	{
		private static readonly Vector3[] LocalCorners =
			[new(0f, 0f, 0f), new(1f, 0f, 0f), new(0f, 1f, 0f), new(1f, 1f, 0f)];

		private Matrix4x4 _view;
		private Frustum _frustum;


		public void SetFrameData(Matrix4x4 view, Frustum frustum)
		{
			_view = view;
			_frustum = frustum;
		}


		public void Execute(
			Span<Guid> entityIds,
			Span<Transform> transforms,
			Span<SpriteRenderer> renderers
		)
		{
			Span<Vector3> worldCorners = stackalloc Vector3[4];

			for (var i = 0; i < entityIds.Length; i++)
			{
				var entityId = entityIds[i];
				ref readonly var renderer = ref renderers[i];

				if (!pipeline._materials.TryGetValue(entityId, out var material))
				{
					material = pipeline.ResolveMaterial(entityId, renderer);
					pipeline._materials[entityId] = material;
				}

				var matrix = transforms[i].WorldMatrix;

				for (var cornerIndex = 0; cornerIndex < worldCorners.Length; cornerIndex++)
				{
					worldCorners[cornerIndex] =
						Vector3.Transform(LocalCorners[cornerIndex], matrix);
				}

				if (!_frustum.Intersects(worldCorners)) continue;

				var localCenter = new Vector3(
					0.5f - material.Pivot.X,
					0.5f - material.Pivot.Y,
					0f
				);
				var worldCenter = Vector3.Transform(localCenter, matrix);
				var depth = Vector3.Transform(worldCenter, _view).Z;
				var payloadIndex = pipeline.AddPayload(renderer, material, matrix);

				renderList.Add(
					pipeline.GetLayer(entityId),
					depth,
					material.TextureId,
					payloadIndex
				);
			}
		}
	}
}
