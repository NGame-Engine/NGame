using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Hosting;
using NGame.ApplicationLifecycle;

namespace NGame.Engine;



public static class NGameInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		// TODO Get rid of [RequiresUnreferencedCode]
		[RequiresUnreferencedCode("RequiresUnreferencedCode")]
		public IHostApplicationBuilder AddNGame() =>
			builder
				.AddApplicationLifecycle()
				.AddAssets()
				.AddDefaultComponents()
				.AddEcs()
				.AddInputs()
				.AddParallelism()
				.AddPrefabs()
				.AddScripts()
				.AddUpdateLoop();
	}



	extension(IHost app)
	{
		public IHost UseNGame() =>
			app
				.UseAssets()
				.UseEcs()
				.UseDefaultComponents()
				.UseParallelism()
				.UsePrefabs();
	}
}
