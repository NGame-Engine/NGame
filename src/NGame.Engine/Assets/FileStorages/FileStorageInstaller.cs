using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace NGame.Assets.FileStorages;



public static class FileStorageInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddFileStorage()
		{
			builder.Services.AddSingleton<IAssetStorage, FileAssetStorage>();
			builder.Services.AddTransient<PackDirectoryReader>();
			return builder;
		}
	}
}
