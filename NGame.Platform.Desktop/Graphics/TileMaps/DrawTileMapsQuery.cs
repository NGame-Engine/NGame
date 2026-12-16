using NGame.Ecs;
using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics.TileMaps;



internal sealed class DrawTileMapsQuery : IQuery<Transform, TileMapRenderer>
{
	private readonly Dictionary<Guid, TileMapInstance> _tileMapInstances = [];


	public void Add(Entity entity, TileMapInstance tileMapInstance)
	{
		_tileMapInstances.Add(entity.Id, tileMapInstance);
	}


	public void Remove(Entity entity)
	{
		var tileMapInstance = _tileMapInstances[entity.Id];
		tileMapInstance.Destroy();
		_tileMapInstances.Remove(entity.Id);
	}


	public void Execute(
		Span<Entity> entities,
		Span<Transform> transforms,
		Span<TileMapRenderer> renderers
	)
	{
		for (var i = 0; i < entities.Length; i++)
		{
			var tileMapInstance = _tileMapInstances[entities[i].Id];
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
