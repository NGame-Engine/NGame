using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.Bridge.InterProcessCommunication;

namespace NGameEditor.Bridge.FrontendRunners;



public interface IFrontendHostRunnerFactory
{
	IHostRunner Create();
}



public class FrontendHostRunnerRunnerFactory(
	IFrontendApi frontendApi,
	IHostRunnerFactory hostRunnerFactory
) : IFrontendHostRunnerFactory
{
	public IHostRunner Create()
	{
		var hostRunner = hostRunnerFactory.Create();
		hostRunner.AddService(frontendApi);
		hostRunner.Open();
		return hostRunner;
	}
}



public static class FrontendHostRunnerInstaller
{
	public static IHostApplicationBuilder AddFrontendHostRunner(this IHostApplicationBuilder builder)
	{
		builder.Services.AddTransient<IFrontendHostRunnerFactory, FrontendHostRunnerRunnerFactory>();
		builder.Services.AddSingleton(services =>
			services.GetRequiredService<IFrontendHostRunnerFactory>().Create()
		);


		return builder;
	}
}
