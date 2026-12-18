using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Widgets.FileBrowsers;
using NGameEditor.App.Widgets.SceneHierarchies.Services;
using NGameEditor.App.Windows.Launcher.Services;
using NGameEditor.App.Windows.SolutionEditor.Widgets.SolutionEditorWindows;

namespace NGameEditor.App.Widgets.SceneHierarchies;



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
		app.UseAssetFileOpener<Prefab, PrefabFileOpener>();

		var prefabFileOpener = app.Services.GetRequiredService<PrefabFileOpener>();

		var projectWindow = app.Services.GetRequiredService<ISolutionEditorWindow>();
		prefabFileOpener.SceneUpdated += x => projectWindow.SetSceneName(x.Name);

		var projectUsageRepository = app.Services.GetRequiredService<IProjectUsageRepository>();
		prefabFileOpener.SceneUpdated +=
			prefab => projectUsageRepository.SetLastOpenedScene(
				projectWindow.SolutionConfig!.SolutionId, prefab.Id);

		return app;
	}
}
