using System.Text.Json;
using NGame.Engine;
using NGameEditor.Backend.Scenes.SceneStates;
using NGameEditor.Bridge.Results;
using Singulink.IO;

namespace NGameEditor.Backend.Scenes;



[Obsolete("Fake class to keep compile working")]
public class SceneSerializerOptionsFactory
{
	public JsonSerializerOptions? Create() =>
		throw new NotSupportedException();
}

[Obsolete]
class SceneFileReader(
	SceneSerializerOptionsFactory sceneSerializerOptionsFactory
)
{
	public Result<BackendScene> ReadSceneFile(IAbsoluteFilePath sceneFilePath)
	{
		var allText = File.ReadAllText(sceneFilePath.PathExport);
		var options = sceneSerializerOptionsFactory.Create();

		var sceneAsset = JsonSerializer.Deserialize<Prefab>(allText, options);
		if (sceneAsset == null)
		{
			return Result.Error($"Unable to read scene {sceneFilePath.PathExport}");
		}

		var duplicateIds =
			sceneAsset
				.Children
				.GroupBy(x => x.Id)
				.Where(x => x.Count() > 1)
				.Select(x => x.Key)
				.ToList();

		if (duplicateIds.Any())
		{
			var duplicateIdString = string.Join(", ", duplicateIds);
			return Result.Error($"Duplicate entity IDs {duplicateIdString}");
		}


		return Result.Success(
			new BackendScene(
				sceneFilePath,
				sceneAsset
			)
		);
	}
}
