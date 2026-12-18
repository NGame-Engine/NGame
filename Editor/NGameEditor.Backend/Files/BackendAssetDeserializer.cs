using System.Text.Json;
using NGame.Engine;
using NGameEditor.Backend.Projects;
using NGameEditor.Backend.UserInterface;
using NGameEditor.Bridge.Results;
using Singulink.IO;

namespace NGameEditor.Backend.Files;



public interface IBackendAssetDeserializer
{
	Result<Asset> ReadAsset(IAbsoluteFilePath absolutePath);
}

[Obsolete]
public class BackendAssetDeserializer(
	AssetSerializerOptionsFactory assetSerializerOptionsFactory,
	ProjectDefinition projectDefinition
) : IBackendAssetDeserializer
{
	private JsonSerializerOptions? Options { get; set; }


	public Result<Asset> ReadAsset(IAbsoluteFilePath absolutePath)
	{
		Options ??= CreateJsonSerializerOptions();


		var allText = File.ReadAllText(absolutePath.PathExport);

		try
		{
			var asset = JsonSerializer.Deserialize<Asset>(allText, Options)!;
			return Result.Success(asset);
		}
		catch (NotSupportedException e)
		{
			var assetTypeIsNotRecognized = e.Message.StartsWith(
				"Deserialization of types without a parameterless constructor",
				StringComparison.OrdinalIgnoreCase
			);

			if (assetTypeIsNotRecognized)
			{
				return Result.Error(
					$"Unknown type of asset at {absolutePath.PathExport}");
			}

			throw;
		}
	}


	private JsonSerializerOptions CreateJsonSerializerOptions()
	{
		var assetTypes = projectDefinition.AssetTypes;
		var options = assetSerializerOptionsFactory.Create(assetTypes);
		options.WriteIndented = true;
		return options;
	}
}
