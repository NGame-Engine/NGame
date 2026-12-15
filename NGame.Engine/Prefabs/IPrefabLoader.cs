using NGame.Engine;

namespace NGame.Prefabs;



public interface IPrefabLoader
{
	Task<Prefab> LoadAsync(Guid id, CancellationToken ct = default);
	Entity Instantiate(Prefab prefab);
	void LoadStartSceneFromConfiguration();
}
