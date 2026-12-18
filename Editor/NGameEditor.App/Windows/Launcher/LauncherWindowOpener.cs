using System;
using System.Linq;
using System.Reactive.Subjects;
using System.Windows.Input;
using NGameEditor.App.Projects;
using NGameEditor.App.Shared;
using NGameEditor.App.Widgets.SceneHierarchies.Services;
using NGameEditor.App.Windows.Launcher.Data;
using NGameEditor.App.Windows.Launcher.Services;
using NGameEditor.App.Windows.Launcher.Widgets.ProjectHistoryViews;
using NGameEditor.Core.Projects;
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
	IProjectSessionProvider sessionProvider,
	PrefabFileOpener prefabFileOpener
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


	private HistoryEntryViewModel CreateHistoryEntryViewModel(ProjectUsage projectUsage) =>
		new(
			projectUsage.ProjectId.ProjectFilePath.Name,
			projectUsage.ProjectId.ProjectFilePath.PathDisplay,
			projectUsage.LastUsed,
			CreateOpenProjectCommand(projectUsage)
		);


	private ICommand CreateOpenProjectCommand(ProjectUsage projectUsage)
	{
		var openProject =
			ReactiveCommand.Create(() => OpenProject(projectUsage));

		var exceptionSink = new Subject<Exception>();
		exceptionSink.Subscribe(exception =>
			dispatcher.DoOnUiThread(() => throw exception)
		);
		openProject.ThrownExceptions.Subscribe(exceptionSink);

		return openProject;
	}


	private void OpenProject(ProjectUsage projectUsage)
	{
		appWindowSwitcher.OpenProject(projectUsage.ProjectId);
		OpenLastScene(projectUsage);
	}


	private void OpenLastScene(ProjectUsage projectUsage)
	{
		if (projectUsage.LastOpenedSceneId is not Guid sceneId) return;

		if (sessionProvider.Current is { } session)
		{
			OpenScene(session, sceneId);
			return;
		}

		sessionProvider.Started += OnStarted;
		return;


		void OnStarted(IProjectSession session)
		{
			sessionProvider.Started -= OnStarted;
			OpenScene(session, sceneId);
		}
	}


	private void OpenScene(IProjectSession session, Guid sceneId)
	{
		var assetFile = session.Assets.TryGetById(sceneId);
		if (assetFile == null) return;

		dispatcher.DoOnUiThread(() => prefabFileOpener.Open(assetFile));
	}
}
