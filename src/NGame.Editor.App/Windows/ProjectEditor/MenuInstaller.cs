using System.Diagnostics;
using System.Reactive.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Shared;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.SceneHierarchies.Services;
using NGame.Editor.App.Windows.About.AboutWindows;
using NGame.Editor.App.Windows.Launcher;
using NGame.Editor.App.Windows.Launcher.Data;
using NGame.Editor.App.Windows.Launcher.Services;
using NGame.Editor.App.Windows.Preferences.PreferencesWindows;
using NGame.Editor.App.Windows.ProjectEditor.Services;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.TopBarMenus;
using NGame.Editor.App.Windows.ProjectSettings.ProjectSettingsWindows;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Projects;
using ReactiveUI;

namespace NGame.Editor.App.Windows.ProjectEditor;



public static class MenuInstaller
{
	public static IHostApplicationBuilder AddMenu(this IHostApplicationBuilder builder)
	{
		builder.Services.AddSingleton<MenuViewModel>();
		builder.AddView<MenuView, MenuViewModel>();

		builder.Services.AddTransient<MenuInitializer>();

		return builder;
	}


	public static IAvaloniaApp UseMenu(this IAvaloniaApp app)
	{
		app.Services.GetRequiredService<MenuInitializer>().Initialize();
		return app;
	}



	private class MenuInitializer(
		MenuViewModel menuViewModel,
		IAboutWindow aboutWindow,
		IProjectSettingsWindow projectSettingsWindow,
		IPreferencesWindow preferencesWindow,
		ISceneSaver sceneSaver,
		ISolutionSessionProvider sessionProvider,
		ISolutionUsageRepository usageRepository,
		IProjectEditorWindow projectEditorWindow,
		ILauncherWindowOpener launcherWindowOpener,
		IFilePickerOpener filePickerOpener,
		IEditorExitService editorExitService,
		IEditorHistory history
	)
	{
		public void Initialize()
		{
			var hasSession = sessionProvider.CurrentChanged.Select(session => session != null);
			var canUndo = Observable.Create<bool>(observer =>
			{
				Action handler = () => observer.OnNext(history.CanUndo);
				history.Changed += handler;
				observer.OnNext(history.CanUndo);
				return System.Reactive.Disposables.Disposable.Create(() =>
					history.Changed -= handler
				);
			});
			var canRedo = Observable.Create<bool>(observer =>
			{
				Action handler = () => observer.OnNext(history.CanRedo);
				history.Changed += handler;
				observer.OnNext(history.CanRedo);
				return System.Reactive.Disposables.Disposable.Create(() =>
					history.Changed -= handler
				);
			});

			menuViewModel.Undo = ReactiveCommand.CreateFromTask(
				async () => await history.UndoAsync(),
				canUndo
			);
			menuViewModel.Redo = ReactiveCommand.CreateFromTask(
				async () => await history.RedoAsync(),
				canRedo
			);

			history.Changed += UpdateHistoryHeaders;
			UpdateHistoryHeaders();

			menuViewModel.SaveScene = ReactiveCommand.CreateFromTask(
				async () => await sceneSaver.SaveCurrentSceneAsync(),
				hasSession
			);
			menuViewModel.OpenAboutWindow = ReactiveCommand.Create(aboutWindow.Open);
			menuViewModel.OpenProjectSettings = ReactiveCommand.Create(projectSettingsWindow.Open);
			menuViewModel.ReloadProject = ReactiveCommand.CreateFromTask(ReloadProject, hasSession);
			menuViewModel.OpenDocumentation = ReactiveCommand.Create(() =>
				Process.Start(
					new ProcessStartInfo
					{
						FileName = "https://github.com/NGame-Engine/NGame/tree/main/docs",
						UseShellExecute = true,
					}
				)
			);
			menuViewModel.OpenGame = ReactiveCommand.CreateFromTask(OpenGame);
			menuViewModel.CloseGame = ReactiveCommand.Create(launcherWindowOpener.Open);
			menuViewModel.OpenPreferences = ReactiveCommand.Create(preferencesWindow.Open);
			menuViewModel.Exit = ReactiveCommand.CreateFromTask(editorExitService.Exit);

			projectEditorWindow.Opened += _ => RefreshRecentGames();
			RefreshRecentGames();

			sessionProvider.CurrentChanged
				.ObserveOn(UiThreadScheduler.Capture())
				.Subscribe(UpdateExecutableProjects);
		}


		private void UpdateExecutableProjects(ISolutionSession? session)
		{
			if (session is null)
			{
				menuViewModel.SetExecutableProjects([]);
				return;
			}

			var projects = session.Layout.ExecutableProjects
				.Select(project => new SwitchProjectViewModel(
					project.Name,
					project == session.MainProject,
					ReactiveCommand.CreateFromTask(() => SelectProject(session, project))
				))
				.ToList();

			menuViewModel.SetExecutableProjects(projects);
		}


		private async Task SelectProject(
			ISolutionSession session,
			SolutionProject project
		)
		{
			if (session.MainProject == project) return;

			var solutionId = projectEditorWindow.SolutionId;
			if (solutionId is null) return;

			usageRepository.SetMainProject(
				solutionId,
				session.Layout.ToStoredPath(project)
			);
			await sessionProvider.Load(solutionId);
		}


		private void UpdateHistoryHeaders()
		{
			menuViewModel.UndoHeader = history.CanUndo
				? $"Undo {history.UndoDescription}"
				: "Undo";
			menuViewModel.RedoHeader = history.CanRedo
				? $"Redo {history.RedoDescription}"
				: "Redo";
		}


		private void RefreshRecentGames()
		{
			var recentGames = usageRepository
				.GetAll()
				.OrderByDescending(usage => usage.LastUsed)
				.Select(usage =>
				{
					var solutionId = usage.SolutionId;

					return new RecentGameViewModel(
						solutionId.SolutionFilePath.Name,
						solutionId.SolutionFilePath.PathDisplay,
						ReactiveCommand.Create(() => launcherWindowOpener.OpenSolution(solutionId))
					);
				})
				.ToList();

			menuViewModel.SetRecentGames(recentGames);
		}


		private async Task OpenGame()
		{
			var storageProvider = projectEditorWindow.Window?.StorageProvider;
			if (storageProvider == null) return;

			var filePaths = await filePickerOpener.OpenFilePicker(
				storageProvider,
				SolutionFilePicker.CreateOptions()
			);

			if (filePaths.Count == 0) return;

			launcherWindowOpener.OpenSolution(new SolutionId(filePaths[0]));
		}


		private async Task ReloadProject()
		{
			var solutionId = projectEditorWindow.SolutionId;
			if (solutionId == null) return;

			await sessionProvider.Load(solutionId);
		}
	}
}
