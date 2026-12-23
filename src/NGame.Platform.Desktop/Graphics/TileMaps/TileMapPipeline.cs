using System.Numerics;
using NGame.Ecs;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Platform.Desktop.Graphics.Rendering;

namespace NGame.Platform.Desktop.Graphics.TileMaps;



internal class TileMapPipeline(
	LowLevelCalls lowLevelCalls,
	uint program,
	IEcs ecs,
	TileMapInstanceFactory tileMapInstanceFactory,
	GlobalDataBuffer globalDataBuffer
) : IComponentChangeListener<TileMapRenderer>, IRenderPipeline
{
	private const int InitialPayloadCapacity = 16;

	private readonly Dictionary<Guid, TileMapInstance> _tileMapInstances = [];
	private TileMapPayload[] _payloads = new TileMapPayload[InitialPayloadCapacity];
	private int _payloadCount;


	public void Add(Guid entityId, TileMapRenderer component)
	{
		var transform = ecs.GetComponent<Transform>(entityId);
		var tileMapInstance = tileMapInstanceFactory.Create(component, transform);
		_tileMapInstances.Add(entityId, tileMapInstance);
	}


	public void Remove(Guid entityId, TileMapRenderer component)
	{
		var tileMapInstance = _tileMapInstances[entityId];
		tileMapInstance.Destroy();
		_tileMapInstances.Remove(entityId);
	}


	public void Collect(RenderList renderList)
	{
		_payloadCount = 0;

		var query = new CollectTileMaps(this, renderList);
		ecs.Execute<CollectTileMaps, Transform, TileMapRenderer>(ref query);
	}


	public void Prepare(ReadOnlySpan<RenderItem> items)
	{
		foreach (ref readonly var item in items)
		{
			var payload = _payloads[item.PayloadIndex];
			payload.Instance.UploadTransform(payload.WorldMatrix);
		}
	}


	public void DrawRun(ReadOnlySpan<RenderItem> items)
	{
		if (items.Length == 0) return;

		lowLevelCalls.UseProgram(program);
		lowLevelCalls.EnableDefaultBlending();

		foreach (ref readonly var item in items)
		{
			_payloads[item.PayloadIndex].Instance.Draw();
		}
	}


	public void Destroy()
	{
		foreach (var tileMapInstance in _tileMapInstances.Values)
		{
			tileMapInstance.Destroy();
		}

		_tileMapInstances.Clear();
		lowLevelCalls.DeleteProgram(program);
	}


	private TileMapInstance GetInstance(Guid entityId) => _tileMapInstances[entityId];


	private int GetLayer(Guid entityId) =>
		ecs.GetOptionalComponent<RenderLayer>(entityId).Layer;


	private float GetDepth(in Vector3 worldCenter) =>
		Vector3.Transform(worldCenter, globalDataBuffer.CameraView).Z;


	private int AddPayload(TileMapInstance instance, in Matrix4x4 worldMatrix)
	{
		EnsurePayloadCapacity(_payloadCount + 1);

		_payloads[_payloadCount] = new TileMapPayload(instance, worldMatrix);
		return _payloadCount++;
	}


	private void EnsurePayloadCapacity(int capacity)
	{
		if (_payloads.Length >= capacity) return;

		var newCapacity = Math.Max(capacity, _payloads.Length * 2);
		Array.Resize(ref _payloads, newCapacity);
	}



	private readonly record struct TileMapPayload(
		TileMapInstance Instance,
		Matrix4x4 WorldMatrix
	);



	private sealed class CollectTileMaps(
		TileMapPipeline pipeline,
		RenderList renderList
	) : IQuery<Transform, TileMapRenderer>
	{
		public void Execute(
			Span<Guid> entityIds,
			Span<Transform> transforms,
			Span<TileMapRenderer> renderers
		)
		{
			for (var i = 0; i < entityIds.Length; i++)
			{
				var entityId = entityIds[i];
				var transform = transforms[i];
				var size = renderers[i].RectangleSize;
				var localCenter = new Vector3(
					size.X * 0.5f,
					size.Y * 0.5f,
					0f
				);
				var worldCenter = Vector3.Transform(localCenter, transform.WorldMatrix);
				var depth = pipeline.GetDepth(worldCenter);
				var layer = pipeline.GetLayer(entityId);
				var payloadIndex = pipeline.AddPayload(
					pipeline.GetInstance(entityId),
					transform.WorldMatrix
				);

				renderList.Add(layer, depth, 0u, payloadIndex);
			}
		}
	}
}
