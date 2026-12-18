using System;
using System.Diagnostics;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NGame.Platform.Editor;
using NGameEditor.App.Widgets.Progress.Data;
using NGameEditor.App.Windows.SolutionEditor.Data;
using ServiceWire.TcpIp;
using Singulink.IO;

namespace NGameEditor.App.Backends;



public interface IBackendRunner
{
	Task StartBackend(SolutionConfig solutionConfig);
	IBackendIpcApi? GetApi();
	void CloseBackend();
}



public sealed class BackendRunner(
	IEditorLogger editorLogger,
	IEditorProcessService editorProcessService,
	ILogger<BackendRunner> logger
)
	: IBackendRunner, IDisposable
{
	private BackendProcess? BackendProcess { get; set; }
	private TcpClient<IBackendIpcApi>? TcpClient { get; set; }


	public IBackendIpcApi? GetApi() => TcpClient?.Proxy;


	public void CloseBackend()
	{
		var tcpClient = TcpClient;
		TcpClient = null;
		if (tcpClient != null)
		{
			logger.LogInformation("Stopping Backend Service...");
			tcpClient.Dispose();
			logger.LogInformation("Backend Service stopped successfully");
		}

		var backendProcess = BackendProcess;
		BackendProcess = null;
		backendProcess?.Dispose();
	}


	void IDisposable.Dispose() => CloseBackend();


	// TEMPORARY DEBUG FOR FLAKY ERROR BEHAVIOUR
	private StackTrace? _stackTrace;
	// TEMPORARY DEBUG FOR FLAKY ERROR BEHAVIOUR /


	public async Task StartBackend(SolutionConfig solutionConfig)
	{
		// TEMPORARY DEBUG FOR FLAKY ERROR BEHAVIOUR
		if (BackendProcess != null)
		{
			throw new InvalidOperationException($"DUPLICATE BACKEND START FROM STACKTRACE {_stackTrace}");
		}

		_stackTrace = new StackTrace();
		// TEMPORARY DEBUG FOR FLAKY ERROR BEHAVIOUR /

		using var process = editorProcessService.ShowProcess("Starting backend...");

		CloseBackend();

		var editorProjectFile = solutionConfig.EditorProject;

		var isBuiltSuccessfully = await TryBuildProject(editorProjectFile);
		if (!isBuiltSuccessfully) return;

		BackendProcess = BackendProcess.Create(editorProjectFile, editorLogger, logger);
		var port = await BackendProcess.Start();
		if (port == null) return;

		var ipEndPoint = new IPEndPoint(IPAddress.Loopback, port.Value);
		TcpClient = new TcpClient<IBackendIpcApi>(ipEndPoint);
	}


	private async Task<bool> TryBuildProject(IAbsoluteFilePath editorProjectFile)
	{
		using var buildProcess = new Process();
		buildProcess.StartInfo = new ProcessStartInfo
		{
			FileName = "dotnet",
			ArgumentList = { "build", editorProjectFile.PathDisplay },
			CreateNoWindow = true,
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		};

		var logStringBuilder = new StringBuilder();
		buildProcess.OutputDataReceived += (_, e) =>
			logStringBuilder.AppendLine(e.Data);

		buildProcess.ErrorDataReceived += (_, e) =>
			logStringBuilder.AppendLine(e.Data);

		buildProcess.Start();
		buildProcess.BeginOutputReadLine();
		buildProcess.BeginErrorReadLine();
		await buildProcess.WaitForExitAsync();

		var output = logStringBuilder.ToString();

		if (buildProcess.ExitCode != 0)
		{
			logger.LogError("Project Build: {Output}", output);
			editorLogger.LogError("Error during build", output);
			return false;
		}

		logger.LogInformation("Project Build: {Output}", output);
		return true;
	}
}
