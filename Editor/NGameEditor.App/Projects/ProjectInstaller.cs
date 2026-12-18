using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Windows.ProjectEditor;
using NGameEditor.Core;

namespace NGameEditor.App.Projects;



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
