using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using NGameEditor.Bridge;

namespace NGameEditor.App.Windows.SolutionEditor;



public static class ProjectWindowInstaller
{
	public static IHostApplicationBuilder AddProjectWindow(this IHostApplicationBuilder builder)
	{
		builder.Services.AddSingleton<SceneState>();
		builder.Services.AddSingleton<SelectedEntitiesState>();

		builder.AddIpcCommon();
		builder.AddBackendCommandSender();


		return builder;
	}
}
