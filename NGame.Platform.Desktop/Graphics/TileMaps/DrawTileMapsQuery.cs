using NGame.Ecs;
using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics.TileMaps;



internal sealed class DrawTileMapsQuery : IQuery<Transform, TileMapRenderer>
{
	private readonly Dictionary<Guid, TileMapInstance> _tileMapInstances = [];


	public void Add(Guid entityId, TileMapInstance tileMapInstance)
	{
		_tileMapInstances.Add(entityId, tileMapInstance);
	}


	public void Remove(Guid entityId)
	{
		var tileMapInstance = _tileMapInstances[entityId];
		tileMapInstance.Destroy();
		_tileMapInstances.Remove(entityId);
	}


	public void Execute(
		Span<Guid> entityIds,
		Span<Transform> transforms,
		Span<TileMapRenderer> renderers
	)
	{
		for (var i = 0; i < entityIds.Length; i++)
		{
			var tileMapInstance = _tileMapInstances[entityIds[i]];
			tileMapInstance.Draw(transforms[i]);
		}
	}


	public void Destroy()
	{
		foreach (var tileMapInstance in _tileMapInstances.Values)
		{
			tileMapInstance.Destroy();
		}

		_tileMapInstances.Clear();
	}
}
