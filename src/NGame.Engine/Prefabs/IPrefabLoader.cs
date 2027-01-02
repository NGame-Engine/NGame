using NGame.Engine;

namespace NGame.Prefabs;



public interface IPrefabLoader
{
	Task<Prefab> LoadAsync(Guid id, CancellationToken ct = default);
	Guid Instantiate(Prefab prefab);
	void LoadStartSceneFromConfiguration();
	Task LoadStartSceneFromConfigurationAsync(CancellationToken ct = default);
}
