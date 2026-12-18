using System.Text.Json;
using System.Text.Json.Serialization;
using NGame.Engine;
using NGameEditor.Bridge.Results;
using NGameEditor.Bridge.Shared;

namespace NGameEditor.Backend.Scenes;



internal interface ISceneFileIdReader
{
	Result<Guid> GetId(CompatibleAbsolutePath sceneFilePath);
}



class SceneFileIdReader(IEnumerable<JsonConverter> jsonConverters) : ISceneFileIdReader
{
	public Result<Guid> GetId(CompatibleAbsolutePath sceneFilePath)
	{
		var allText = File.ReadAllText(sceneFilePath.Path);

		var options = new JsonSerializerOptions();
		foreach (var jsonConverter in jsonConverters)
		{
			options.Converters.Add(jsonConverter);
		}

		var sceneAsset = JsonSerializer.Deserialize<Prefab>(allText, options);

		if (sceneAsset == null)
		{
			return Result.Error($"Unable to read scene {sceneFilePath.Path}");
		}


		var id = sceneAsset.Id;
		return Result.Success(id);
	}
}
