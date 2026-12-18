using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using NGame.Editor.App.Shared;
using NGame.Editor.App.Windows.Launcher.Data;
using Singulink.IO;

namespace NGame.Editor.App.Windows.Launcher.Services;



public interface IProjectUsageRepository
{
	List<ProjectUsage> GetAll();
	void MarkProjectAsOpened(ProjectId projectId);
	void SetLastOpenedScene(ProjectId projectId, Guid sceneId);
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
				new ProjectIdConverter()
			}
		};


	public List<ProjectUsage> GetAll() =>
		ReadAppConfiguration()?.Entries.ToList() ?? [];


	public void MarkProjectAsOpened(ProjectId projectId)
	{
		var projectUsage = GetEntry(projectId);
		projectUsage.LastUsed = DateTime.UtcNow;
		SaveEntry(projectUsage);
	}


	public void SetLastOpenedScene(ProjectId projectId, Guid sceneId)
	{
		var projectUsage = GetEntry(projectId);
		projectUsage.LastOpenedSceneId = sceneId;
		SaveEntry(projectUsage);
	}


	private ProjectUsage GetEntry(ProjectId projectId) =>
		GetProjectHistory()
			.Entries
			.FirstOrDefault(x => x.ProjectId == projectId)
		?? new ProjectUsage(projectId);


	private void SaveEntry(ProjectUsage projectUsage)
	{
		var projectHistory = GetProjectHistory();

		projectHistory
			.Entries
			.RemoveAll(x => x.ProjectId == projectUsage.ProjectId);

		projectHistory.Entries.Add(projectUsage);
		SaveAppConfiguration(projectHistory);
	}


	private ProjectHistory GetProjectHistory() =>
		ReadAppConfiguration() ?? new ProjectHistory();


	private ProjectHistory? ReadAppConfiguration()
	{
		var configFilePath = GetConfigFilePath();
		if (!configFilePath.Exists) return null;

		var allText = File.ReadAllText(configFilePath.PathExport);
		return JsonSerializer.Deserialize<ProjectHistory>(allText, JsonSerializerOptions);
	}


	private void SaveAppConfiguration(ProjectHistory projectHistory)
	{
		var configFilePath = GetConfigFilePath();

		var json = JsonSerializer.Serialize(projectHistory, JsonSerializerOptions);
		FileHelper.SaveFileContentViaIntermediate(json, configFilePath);
	}


	private IAbsoluteFilePath GetConfigFilePath() =>
		specialDirectoryProvider
			.GetUserDirectory()
			.CombineFile("project-history.json");
}
