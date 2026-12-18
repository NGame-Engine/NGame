using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using NGameEditor.App.Shared;
using NGameEditor.App.Windows.Launcher.Data;
using NGameEditor.Bridge.Shared;
using Singulink.IO;

namespace NGameEditor.App.Windows.Launcher.Services;



public interface IProjectUsageRepository
{
	List<SolutionUsage> GetAll();
	void MarkProjectAsOpened(SolutionId solutionId);
	void SetLastOpenedScene(SolutionId solutionId, Guid sceneId);
}



public class ProjectUsageRepository(
	ISpecialDirectoryProvider specialDirectoryProvider
) : IProjectUsageRepository
{
	private static readonly JsonSerializerOptions JsonSerializerOptions =
		new()
		{
			WriteIndented = true,
			Converters =
			{
				new SolutionIdConverter()
			}
		};


	public List<SolutionUsage> GetAll() =>
		ReadAppConfiguration()?.Entries.ToList() ?? [];


	public void MarkProjectAsOpened(SolutionId solutionId)
	{
		var projectUsage = GetEntry(solutionId);
		projectUsage.LastUsed = DateTime.UtcNow;
		SaveEntry(projectUsage);
	}


	public void SetLastOpenedScene(SolutionId solutionId, Guid sceneId)
	{
		var projectUsage = GetEntry(solutionId);
		projectUsage.LastOpenedSceneId = sceneId;
		SaveEntry(projectUsage);
	}


	private SolutionUsage GetEntry(SolutionId solutionId) =>
		GetSolutionHistory()
			.Entries
			.FirstOrDefault(x => x.SolutionId == solutionId)
		?? new SolutionUsage(solutionId);


	private void SaveEntry(SolutionUsage solutionUsage)
	{
		var solutionHistory = GetSolutionHistory();

		solutionHistory
			.Entries
			.RemoveAll(x => x.SolutionId == solutionUsage.SolutionId);

		solutionHistory.Entries.Add(solutionUsage);
		SaveAppConfiguration(solutionHistory);
	}


	private SolutionHistory GetSolutionHistory() =>
		ReadAppConfiguration() ?? new SolutionHistory();


	private SolutionHistory? ReadAppConfiguration()
	{
		var configFilePath = GetConfigFilePath();
		if (!configFilePath.Exists) return null;

		var allText = File.ReadAllText(configFilePath.PathExport);
		return JsonSerializer.Deserialize<SolutionHistory>(allText, JsonSerializerOptions);
	}


	private void SaveAppConfiguration(SolutionHistory solutionHistory)
	{
		var configFilePath = GetConfigFilePath();

		var json = JsonSerializer.Serialize(solutionHistory, JsonSerializerOptions);
		FileHelper.SaveFileContentViaIntermediate(json, configFilePath);
	}


	private IAbsoluteFilePath GetConfigFilePath() =>
		specialDirectoryProvider
			.GetUserDirectory()
			.CombineFile("solution-history.json");
}
