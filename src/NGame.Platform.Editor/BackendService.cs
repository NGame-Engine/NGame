using System.Net;
using Microsoft.Extensions.Hosting;
using ServiceWire.TcpIp;

namespace NGame.Platform.Editor;



public class BackendService(
	IBackendIpcApi backendIpcApi
) : IHostedService
{
	private TcpHost? TcpHost { get; set; }


	public Task StartAsync(CancellationToken cancellationToken)
	{
		var ipEndPoint = new IPEndPoint(IPAddress.Loopback, 0);

		TcpHost = new TcpHost(ipEndPoint);
		TcpHost.AddService(backendIpcApi);
		TcpHost.Open();

		Console.WriteLine($"{IBackendIpcApi.PortPrefix}{ipEndPoint.Port}");

		return Task.CompletedTask;
	}


	public Task StopAsync(CancellationToken cancellationToken)
	{
		TcpHost?.Close();
		return Task.CompletedTask;
	}
}
