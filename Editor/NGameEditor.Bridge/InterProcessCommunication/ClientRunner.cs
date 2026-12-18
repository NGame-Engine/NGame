using System.Net;
using NGameEditor.Bridge.Results;
using ServiceWire.TcpIp;

namespace NGameEditor.Bridge.InterProcessCommunication;



public interface IClientRunner<TService> where TService : class
{
	void StartClient(int port);
	Result<TService> GetClientService();
	TService? GetService();
	void CloseCurrentClient();
}



public sealed class ClientRunner<TService> :
	IClientRunner<TService>, IDisposable
	where TService : class
{
	private TcpClient<TService>? TcpClient { get; set; }


	public void StartClient(int port)
	{
		CloseCurrentClient();

		var ipEndPoint = new IPEndPoint(IPAddress.Loopback, port);
		TcpClient = new TcpClient<TService>(ipEndPoint);
	}


	public Result<TService> GetClientService() =>
		TcpClient == null
			? Result.Error("Client not running")
			: Result.Success(TcpClient.Proxy);


	public TService? GetService() => TcpClient?.Proxy;


	public void CloseCurrentClient()
	{
		var tcpClient = TcpClient;
		TcpClient = null;
		tcpClient?.Dispose();
	}


	public void Dispose()
	{
		CloseCurrentClient();
	}
}
