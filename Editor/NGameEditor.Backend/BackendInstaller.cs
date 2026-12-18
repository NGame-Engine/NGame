using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Platform.Editor.Setup;
using NGameEditor.Backend.Configurations;
using NGameEditor.Backend.Files;
using NGameEditor.Backend.InterProcessCommunication;
using NGameEditor.Backend.Projects;
using NGameEditor.Backend.Scenes;
using NGameEditor.Backend.UserInterface;

namespace NGameEditor.Backend;



public static class BackendInstaller
{
	[Obsolete]
	public static void AddEditorBackend(this IHostApplicationBuilder builder)
	{
		builder.Services.AddTransient<IApplicationConfigurationValidator, ApplicationConfigurationValidator>();
		builder.Services.AddSingleton(services =>
			services
				.GetRequiredService<IApplicationConfigurationValidator>()
				.Validate(builder.Configuration)
		);

		builder.AddEditorPlatform();

		builder.AddConfigurations();
		builder.AddProjects();
		builder.AddScenes();
		builder.AddBackendIpc();
		builder.AddUserInterface();
		builder.AddProjectFiles();
	}


	public static IHost UseEditorBackend(this IHost app) =>
		app
			.UseEditorPlatform();
}
