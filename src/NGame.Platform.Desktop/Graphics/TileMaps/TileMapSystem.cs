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
	

	public void Add(Entity entity, TileMapRenderer component)
	{
		var transform = ecs.GetComponent<Transform>(entity);
		var tileMapInstance = tileMapInstanceFactory.Create(component, transform);
		drawTileMapsQuery.Add(entity, tileMapInstance);
	}


	public void Remove(Entity entity, TileMapRenderer component)
	{
		drawTileMapsQuery.Remove(entity);
	}


	public void Update()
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
