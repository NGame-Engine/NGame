using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Windows.ProjectEditor;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;
using NGame.Editor.Core;
using NGame.Editor.Core.Persistence;

namespace NGame.Editor.App.Solutions;



public static class SolutionInstaller
{
	public static IHostApplicationBuilder AddSolutionSessions(this IHostApplicationBuilder builder)
	{
		builder.AddEditorCore();
		builder.Services.AddSingleton<ISolutionSessionProvider, SolutionSessionProvider>();

		return builder;
	}


	public static IAvaloniaApp UseSolutionSessions(this IAvaloniaApp app)
	{
		app
			.SetUpService<ISolutionSessionProvider>()
			.WhenProjectOpened(x => solutionId => _ = x.Load(solutionId));

		var sessionProvider = app.Services.GetRequiredService<ISolutionSessionProvider>();
		var projectEditorWindow = app.Services.GetRequiredService<IProjectEditorWindow>();
		projectEditorWindow.Closing += sessionProvider.Close;

		var persistence = app.Services.GetRequiredService<IDocumentPersistence>();
		var editorLogger = app.Services.GetRequiredService<IEditorLogger>();
		persistence.SaveFailed += (_, result) => editorLogger.Log(result.Errors);

		return app;
	}
}
