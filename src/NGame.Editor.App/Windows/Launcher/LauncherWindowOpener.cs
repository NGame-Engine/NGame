using System.Reactive.Linq;
using System.Windows.Input;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Shared;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.SceneHierarchies.Services;
using NGame.Editor.App.Windows.Launcher.Data;
using NGame.Editor.App.Windows.Launcher.Services;
using NGame.Editor.App.Windows.Launcher.Widgets.SolutionHistoryViews;
using NGame.Editor.Core.Projects;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Launcher;



public interface ILauncherWindowOpener
{
	void Open();
	void OpenSolution(SolutionId solutionId);
}



public class LauncherWindowOpener(
	ISolutionUsageRepository usageRepository,
	SolutionHistoryViewModel solutionHistoryViewModel,
	IAppWindowSwitcher appWindowSwitcher,
	IUiThreadDispatcher dispatcher,
	ISolutionSessionProvider sessionProvider,
	PrefabFileOpener prefabFileOpener
)
	: ILauncherWindowOpener
{
	public void Open()
	{
		var historyEntries =
			usageRepository
				.GetAll()
				.OrderByDescending(x => x.LastUsed)
				.Select(CreateHistoryEntryViewModel);

		solutionHistoryViewModel.SetHistoryEntries(historyEntries);

		appWindowSwitcher.OpenLauncherWindow();
	}


	private HistoryEntryViewModel CreateHistoryEntryViewModel(SolutionUsage solutionUsage) =>
		new(
			solutionUsage.SolutionId.SolutionFilePath.Name,
			solutionUsage.SolutionId.SolutionFilePath.PathDisplay,
			solutionUsage.LastUsed,
			CreateOpenSolutionCommand(solutionUsage)
		);


	private ICommand CreateOpenSolutionCommand(SolutionUsage solutionUsage)
	{
		var openSolution =
			ReactiveCommand.Create(() => OpenSolution(solutionUsage));

		openSolution.ThrownExceptions
			.ObserveOn(UiThreadScheduler.Capture())
			.Subscribe(exception => throw exception);

		return openSolution;
	}


	public void OpenSolution(SolutionId solutionId)
	{
		appWindowSwitcher.OpenSolution(solutionId);

		var solutionUsage = usageRepository.Get(solutionId);
		if (solutionUsage == null) return;

		OpenLastScene(solutionUsage);
	}


	private void OpenSolution(SolutionUsage solutionUsage) =>
		OpenSolution(solutionUsage.SolutionId);


	private void OpenLastScene(SolutionUsage solutionUsage)
	{
		var sceneId = solutionUsage.LastOpenedSceneId;
		if (sceneId == null) return;

		sessionProvider.CurrentChanged
			.Where(session => session != null)
			.Take(1)
			.Subscribe(session => OpenScene(session!, sceneId.Value));
	}


	private void OpenScene(ISolutionSession session, Guid sceneId)
	{
		var assetFile = session.Assets.TryGetById(sceneId);
		if (assetFile == null) return;

		dispatcher.DoOnUiThread(() => prefabFileOpener.Open(assetFile));
	}
}
