using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Windows.ProjectEditor;
using NGame.Editor.Core;

namespace NGame.Editor.App.Projects;



public static class ProjectInstaller
{
	public static IHostApplicationBuilder AddProjectSessions(this IHostApplicationBuilder builder)
	{
		builder.AddEditorCore();
		builder.Services.AddSingleton<IProjectSessionProvider, ProjectSessionProvider>();

		return builder;
	}


	public static IAvaloniaApp UseProjectSessions(this IAvaloniaApp app)
	{
		app
			.SetUpService<IProjectSessionProvider>()
			.WhenProjectOpened(x => projectId => _ = x.Load(projectId));

		return app;
	}
}
