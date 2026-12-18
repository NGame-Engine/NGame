using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using NGameEditor.App.Windows.Launcher.Data;
using Singulink.IO;

namespace NGameEditor.App.Windows.SolutionEditor.Data;



public interface ISolutionConfigJsonRepository
{
	Task<SolutionConfigJsonModel> GetSolutionConfig(SolutionId solutionId);
	Task Save(SolutionId solutionId, SolutionConfigJsonModel jsonModel);
}



public class SolutionConfigJsonRepository : ISolutionConfigJsonRepository
{
	private static readonly string ConfigFileEnding = ".ngeditor.json";

	private static JsonSerializerOptions SerializerOptions { get; } =
		new()
		{
			WriteIndented = true
		};


	public async Task<SolutionConfigJsonModel> GetSolutionConfig(SolutionId solutionId)
	{
		var existing = await GetExisting(solutionId);
		if (existing != null) return existing;

		var solutionConfigJsonModel = new SolutionConfigJsonModel();
		await Save(solutionId, solutionConfigJsonModel);

		return solutionConfigJsonModel;
	}


	public async Task Save(SolutionId solutionId, SolutionConfigJsonModel jsonModel)
	{
		var configFilePath = GetConfigFilePath(solutionId);
		var json = JsonSerializer.Serialize(jsonModel, SerializerOptions);
		await File.WriteAllTextAsync(configFilePath.PathExport, json);
	}

	private static IAbsoluteFilePath GetConfigFilePath(SolutionId solutionId)
	{
		var solutionFilePath = solutionId.SolutionFilePath;
		var solutionFilePathString = solutionFilePath.PathExport;
		var configFilePathString = $"{solutionFilePathString}{ConfigFileEnding}";
		return FilePath.ParseAbsolute(configFilePathString);
	}



	private static async Task<SolutionConfigJsonModel?> GetExisting(SolutionId solutionId)
	{
		var configFilePath = GetConfigFilePath(solutionId);

		if (!configFilePath.Exists) return null;

		var path = configFilePath.PathExport;
		await using var fileStream = File.OpenRead(path);
		return await JsonSerializer.DeserializeAsync<SolutionConfigJsonModel>(fileStream);
	}
}
