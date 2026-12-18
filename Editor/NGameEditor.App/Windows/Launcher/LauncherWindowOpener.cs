using System;
using System.IO;
using System.Linq;
using System.Reactive.Subjects;
using System.Threading.Tasks;
using System.Windows.Input;
using NGameEditor.App.Shared;
using NGameEditor.App.Widgets.FileBrowsers.Services;
using NGameEditor.App.Widgets.SceneHierarchies.Services;
using NGameEditor.App.Windows.Launcher.Data;
using NGameEditor.App.Windows.Launcher.Services;
using NGameEditor.App.Windows.Launcher.Widgets.ProjectHistoryViews;
using ReactiveUI;

namespace NGameEditor.App.Windows.Launcher;



public interface ILauncherWindowOpener
{
	void Open();
}



public class LauncherWindowOpener(
	IProjectUsageRepository usageRepository,
	ProjectHistoryViewModel projectHistoryViewModel,
	IAppWindowSwitcher appWindowSwitcher,
	IUiThreadDispatcher dispatcher,
	PrefabFileOpener prefabFileOpener,
	IFileBrowserService fileBrowserService
)
	: ILauncherWindowOpener
{
	public void Open()
	{
		var projectHistoryEntries =
			usageRepository
				.GetAll()
				.OrderByDescending(x => x.LastUsed)
				.Select(CreateHistoryEntryViewModel);

		projectHistoryViewModel.SetHistoryEntries(projectHistoryEntries);

		appWindowSwitcher.OpenLauncherWindow();
	}


	private HistoryEntryViewModel CreateHistoryEntryViewModel(SolutionUsage solutionUsage) =>
		new(
			solutionUsage.SolutionId.SolutionFilePath.Name,
			solutionUsage.SolutionId.SolutionFilePath.PathDisplay,
			solutionUsage.LastUsed,
			CreateOpenProjectCommand(solutionUsage)
		);


	private ICommand CreateOpenProjectCommand(SolutionUsage solutionUsage)
	{
		var openProject =
			ReactiveCommand.CreateFromTask(() => OpenProject(solutionUsage));

		var exceptionSink = new Subject<Exception>();
		exceptionSink.Subscribe(exception =>
			dispatcher.DoOnUiThread(() => throw exception)
		);
		openProject.ThrownExceptions.Subscribe(exceptionSink);

		return openProject;
	}


	private async Task OpenProject(SolutionUsage solutionUsage)
	{
		await appWindowSwitcher.OpenSolution(solutionUsage.SolutionId);
		if (solutionUsage.LastOpenedSceneId == null) return;

		var prefabId = solutionUsage.LastOpenedSceneId.Value;
		var assetFileInfo = fileBrowserService.GetAssetFileInfo(prefabId);
		if (assetFileInfo == null) return;
		await using var fileStream = File.OpenRead(assetFileInfo.FilePath.PathExport);
		await prefabFileOpener.Open(fileStream, assetFileInfo.FilePath);
	}
}
