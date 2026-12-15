using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Inputs.Desktop;
using NGame.Inputs.Mobile;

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
			builder.Services.AddSingleton<DesktopRawInputListener>();
			builder.Services.AddSingleton<MobileInputListener>();
			builder.Services
				.AddSingleton<IStaticInputListener, NotSupportedInputListener>();
			return builder;
		}
	}
}
