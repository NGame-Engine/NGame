using System.Reactive.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers;
using NGame.Editor.App.Widgets.SceneHierarchies.Services;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.App.Windows.Launcher.Services;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;

namespace NGame.Editor.App.Widgets.SceneHierarchies;



public static class PrefabSetup
{
	public static IHostApplicationBuilder AddSceneHierarchy(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddSingleton<PrefabFileOpener>();

		return builder;
	}


	public static IAvaloniaApp UseSceneHierarchy(this IAvaloniaApp app)
	{
		app.UseAssetFileOpener<PrefabFileOpener>(PrefabConventions.Discriminator);

		var sessionProvider = app.Services.GetRequiredService<ISolutionSessionProvider>();
		var sceneState = app.Services.GetRequiredService<SceneState>();
		sessionProvider.CurrentChanged
			.Where(session => session == null)
			.Subscribe(_ => sceneState.Clear());

		var prefabFileOpener = app.Services.GetRequiredService<PrefabFileOpener>();

		var projectWindow = app.Services.GetRequiredService<IProjectEditorWindow>();
		prefabFileOpener.SceneUpdated += x => projectWindow.SetSceneName(x.Name);

		var projectUsageRepository = app.Services.GetRequiredService<ISolutionUsageRepository>();
		prefabFileOpener.SceneUpdated += prefab =>
		{
			var projectId = projectWindow.SolutionId;
			if (projectId == null) return;

			projectUsageRepository.SetLastOpenedScene(projectId, prefab.Id);
		};

		return app;
	}
}
