using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Icons;
using NGame.Editor.Core.Persistence;
using NGame.Editor.Core.Plugins;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.Core;



public static class EditorCoreInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddEditorCore()
		{
			builder.Services.AddSingleton<ISolutionLayoutReader, SolutionLayoutReader>();
			builder.Services.AddSingleton<ISolutionBuilder, SolutionBuilder>();
			builder.Services.AddSingleton<ISolutionSessionFactory, SolutionSessionFactory>();
			builder.Services.AddSingleton<IEditorIconLibrary, EditorIconLibrary>();
			builder.Services.AddSingleton<IDocumentPersistence, DocumentPersistence>();
			builder.Services.AddSingleton<EditorPluginLoader>();
			builder.Services.AddSingleton<DotNetProcess>();
			
			builder.Services.AddSingleton<EditorHistory>();
			builder.Services.AddSingleton<IEditorHistory>(services =>
				services.GetRequiredService<EditorHistory>());
			builder.Services.AddSingleton<IEditorMutations>(services =>
				services.GetRequiredService<EditorHistory>());

			return builder;
		}
	}
}
