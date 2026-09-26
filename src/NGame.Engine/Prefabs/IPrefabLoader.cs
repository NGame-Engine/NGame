using NGame.Engine;

namespace NGame.Prefabs;



public interface IPrefabLoader
{
	Entity Instantiate(Prefab prefab);
	void LoadStartSceneFromConfiguration();
}
