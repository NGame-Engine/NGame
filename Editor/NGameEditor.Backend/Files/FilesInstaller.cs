using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace NGameEditor.Backend.Files;



public static class FilesInstaller
{
	[Obsolete]
	public static void AddProjectFiles(this IHostApplicationBuilder builder)
	{
		builder.Services.AddTransient<IAssetController, AssetController>();
		builder.Services.AddTransient<IBackendAssetDeserializer, BackendAssetDeserializer>();
		builder.Services.AddTransient<IAssetTypeDefinitionMapper, AssetTypeDefinitionMapper>();
		builder.Services.AddTransient<IAssetDescriptionReader, AssetDescriptionReader>();


		builder.Services.AddTransient<IProjectFileWatcherFactory, ProjectFileWatcherFactory>();
		builder.Services.AddSingleton(services =>
			services.GetRequiredService<IProjectFileWatcherFactory>().Create()
		);


		builder.Services.AddTransient<IAssetFileWatcherFactory, AssetFileWatcherFactory>();
		builder.Services.AddSingleton(services =>
			services.GetRequiredService<IAssetFileWatcherFactory>().Create()
		);
	}
}
