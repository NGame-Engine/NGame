using System;
using System.Linq;
using System.Reactive.Subjects;
using System.Windows.Input;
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

		var exceptionSink = new Subject<Exception>();
		exceptionSink.Subscribe(exception =>
			dispatcher.DoOnUiThread(() => throw exception)
		);
		openSolution.ThrownExceptions.Subscribe(exceptionSink);

		return openSolution;
	}


	private void OpenSolution(SolutionUsage solutionUsage)
	{
		appWindowSwitcher.OpenSolution(solutionUsage.SolutionId);
		OpenLastScene(solutionUsage);
	}


	private void OpenLastScene(SolutionUsage solutionUsage)
	{
		if (solutionUsage.LastOpenedSceneId is not Guid sceneId) return;

		if (sessionProvider.Current is { } session)
		{
			OpenScene(session, sceneId);
			return;
		}

		sessionProvider.Started += OnStarted;
		return;


		void OnStarted(ISolutionSession session)
		{
			sessionProvider.Started -= OnStarted;
			OpenScene(session, sceneId);
		}
	}


	private void OpenScene(ISolutionSession session, Guid sceneId)
	{
		var assetFile = session.Assets.TryGetById(sceneId);
		if (assetFile == null) return;

		dispatcher.DoOnUiThread(() => prefabFileOpener.Open(assetFile));
	}
}
