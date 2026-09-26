using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace NGame.Assets.ZipStorages;



public static class ZipStorageInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddZipStorage()
		{
			builder.Services.AddTransient<IAssetStorage, ZipStorage>();
			builder.Services.AddTransient<TableOfContentsReader>();
			return builder;
		}
	}
}
