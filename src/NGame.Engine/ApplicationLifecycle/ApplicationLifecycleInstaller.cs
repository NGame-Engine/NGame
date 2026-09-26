using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace NGame.ApplicationLifecycle;



public static class ApplicationLifecycleInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddApplicationLifecycle()
		{
			builder.Services.AddSingleton<DefaultInGameLifeCycle>();
			builder.Services.AddSingleton<INGameLifeCycle>(s =>
				s.GetRequiredService<DefaultInGameLifeCycle>());

			return builder;
		}
	}
}
