using NGame.Engine;
using NGameEditor.Bridge.Results;

namespace NGameEditor.Backend.Scenes.SceneStates;



public static class SceneAssetExtensions
{
	public static Result<Prefab> GetEntityById(
		this Prefab sceneAsset,
		Guid id
	)
	{
		var entityEntry =
			sceneAsset
				.Children
				.FirstOrDefault(x => x.Id == id);

		return
			entityEntry != null
				? Result.Success(entityEntry)
				: Result.Error($"Entity with ID '{id}' not found");
	}


	public static ICollection<Prefab>? FindCollectionWithEntity(
		this ICollection<Prefab> entityEntries,
		Guid id
	)
	{
		var containsId = entityEntries.Any(x => x.Id == id);
		if (containsId) return entityEntries;

		throw new NotImplementedException();
	}
}
