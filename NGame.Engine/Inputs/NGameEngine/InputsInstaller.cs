using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public static class InputsInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddInputs()
		{
			builder.Services.AddSingleton<InputRegistry>();

			builder.Services.AddSingleton<IInput>(services =>
				services.GetRequiredService<InputRegistry>());

			builder.Services.AddSingleton<IInputRegistry>(services =>
				services.GetRequiredService<InputRegistry>());

			return builder;
		}
	}



	extension(IHost app)
	{
		public IHost UseInputs() =>
			app.UseUpdateable<InputRegistry>();
	}
}
