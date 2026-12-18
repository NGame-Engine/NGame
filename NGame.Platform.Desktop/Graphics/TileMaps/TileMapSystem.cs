using NGame.Ecs;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.TileMaps;



internal class TileMapSystem(
	LowLevelCalls lowLevelCalls,
	uint program,
	IEcs ecs,
	TileMapInstanceFactory tileMapInstanceFactory,
	DrawTileMapsQuery drawTileMapsQuery
) : IComponentChangeListener<TileMapRenderer>
{


	public void Add(Guid entityId, TileMapRenderer component)
	{
		var transform = ecs.GetComponent<Transform>(entityId);
		var tileMapInstance = tileMapInstanceFactory.Create(component, transform);
		drawTileMapsQuery.Add(entityId, tileMapInstance);
	}


	public void Remove(Guid entityId, TileMapRenderer component)
	{
		drawTileMapsQuery.Remove(entityId);
	}


	public void Draw()
	{
		lowLevelCalls.UseProgram(program);
		var query = drawTileMapsQuery;
		ecs.Execute<DrawTileMapsQuery, Transform, TileMapRenderer>(ref query);
	}


	public void Destroy()
	{
		drawTileMapsQuery.Destroy();
		lowLevelCalls.DeleteProgram(program);
	}
}
