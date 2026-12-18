using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using NGame.Editor.App.Shared;
using NGame.Editor.App.Windows.Launcher.Data;
using Singulink.IO;

namespace NGame.Editor.App.Windows.Launcher.Services;



public interface ISolutionUsageRepository
{
	/// <summary>
	/// The stored preferences of a solution, or <c>null</c> if the editor has
	/// not opened it before.
	/// </summary>
	SolutionUsage? Get(SolutionId solutionId);

	List<SolutionUsage> GetAll();
	void MarkSolutionAsOpened(SolutionId solutionId);
	void SetLastOpenedScene(SolutionId solutionId, Guid sceneId);
	void SetMainProject(SolutionId solutionId, string? mainProjectPath);
}



public class SolutionUsageRepository(
	ISpecialDirectoryProvider specialDirectoryProvider
) : ISolutionUsageRepository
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


	public SolutionUsage? Get(SolutionId solutionId) =>
		ReadAppConfiguration()?
			.Entries
			.FirstOrDefault(x => x.SolutionId == solutionId);


	public List<SolutionUsage> GetAll() =>
		ReadAppConfiguration()?.Entries.ToList() ?? [];


	public void MarkSolutionAsOpened(SolutionId solutionId)
	{
		var solutionUsage = GetEntry(solutionId);
		solutionUsage.LastUsed = DateTime.UtcNow;
		SaveEntry(solutionUsage);
	}


	public void SetLastOpenedScene(SolutionId solutionId, Guid sceneId)
	{
		var solutionUsage = GetEntry(solutionId);
		solutionUsage.LastOpenedSceneId = sceneId;
		SaveEntry(solutionUsage);
	}


	public void SetMainProject(SolutionId solutionId, string? mainProjectPath)
	{
		var solutionUsage = GetEntry(solutionId);
		solutionUsage.MainProjectPath = mainProjectPath;
		SaveEntry(solutionUsage);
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
