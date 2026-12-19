using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;


namespace NGame.UpdateLoop;



public static class UpdateLoopInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddUpdateLoop()
		{
			builder.Services.Configure<UpdateLoopOptions>(_ => { });

			builder.Services.AddSingleton<Time>();

			builder.Services.AddSingleton<IUpdateTimer, UpdateTimer>();
			builder.Services.AddSingleton<UpdateableLogger>();
			builder.Services.AddFactory<TickTimeCalculator, TickTimeCalculatorFactory>();
			builder.Services.AddSingleton(TimeProvider.System);

			return builder;
		}
	}
}
