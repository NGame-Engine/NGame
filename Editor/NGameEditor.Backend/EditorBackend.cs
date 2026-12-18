using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.Backend.InterProcessCommunication;
using NGameEditor.Bridge;
using NGameEditor.Bridge.InterProcessCommunication;

namespace NGameEditor.Backend;



public static class EditorBackend
{
	public static void Run(IHost app)
	{
		var backendRunner = app.Services.GetRequiredService<IBackendRunner>();
		backendRunner.Run();
	}
}



public interface IBackendRunner
{
	void Run();
}



public class BackendRunner(
	IBackendApi backendApi,
	IHostRunner hostRunner,
	IEnumerable<IBackendStartListener> backendStartListeners,
	IFrontendApi frontendApi,
	IRenderThreadDispatcher renderThreadDispatcher
) : IBackendRunner
{
	public void Run()
	{
		hostRunner.AddService(backendApi);
		hostRunner.Open();

		var port = hostRunner.Port;
		var backendStartedInfo = new BackendStartedInfo(port);
		frontendApi.NotifyBackendRunningOnPort(backendStartedInfo);

		foreach (var backendStartListener in backendStartListeners.OrderBy(x => x.Priority))
		{
			backendStartListener.OnBackendStarted();
		}


		renderThreadDispatcher.Run();


		hostRunner.Close();
	}
}
