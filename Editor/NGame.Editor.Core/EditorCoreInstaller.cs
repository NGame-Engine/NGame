using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.Core;



public static class EditorCoreInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddEditorCore()
		{
			builder.Services.AddSingleton<IProjectBuilder, ProjectBuilder>();
			builder.Services.AddSingleton<IProjectSessionFactory, ProjectSessionFactory>();

			return builder;
		}
	}
}
