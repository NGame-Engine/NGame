using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NGame.Platform.Editor;
using NGameEditor.App.Widgets.Progress.Data;
using Singulink.IO;

namespace NGameEditor.App.Backends;



public sealed class BackendProcess(
	Process process,
	IEditorLogger editorLogger,
	ILogger logger
) : IDisposable
{
	private readonly TaskCompletionSource<int?> _taskCompletionSource = new();


	public static BackendProcess Create(
		IAbsoluteFilePath editorProjectFile,
		IEditorLogger editorLogger,
		ILogger logger
	)
	{
		var process =
			new Process
			{
				StartInfo = new ProcessStartInfo
				{
					FileName = "dotnet",
					ArgumentList =
					{
						"run",
						$"--project={editorProjectFile.PathDisplay}",
						"--no-build",
						"--",
						"--RunEditorBackend=true"
					},
					RedirectStandardOutput = true,
					RedirectStandardError = true,
					UseShellExecute = false,
					CreateNoWindow = true
				}
			};

		return new BackendProcess(process, editorLogger, logger);
	}


	public async Task<int?> Start()
	{
		process.OutputDataReceived += WaitForPort;
		process.OutputDataReceived += LogOutput;

		process.ErrorDataReceived += LogError;

		process.Exited += (_, _) => _taskCompletionSource.TrySetResult(null);

		process.Start();
		process.BeginOutputReadLine();
		process.BeginErrorReadLine();

		return await _taskCompletionSource.Task;
	}


	private void WaitForPort(object sender, DataReceivedEventArgs e)
	{
		if (e.Data == null) return;
		if (!e.Data.StartsWith(IBackendIpcApi.PortPrefix)) return;

		process.OutputDataReceived -= WaitForPort;
		var portString = e.Data[IBackendIpcApi.PortPrefix.Length..];
		var port = int.Parse(portString);
		_taskCompletionSource.TrySetResult(port);
	}


	private void LogOutput(object sender, DataReceivedEventArgs e)
	{
		if (e.Data == null) return;
		logger.LogInformation("Backend: {Message}", e.Data);
	}


	private void LogError(object sender, DataReceivedEventArgs e)
	{
		if (e.Data == null) return;
		editorLogger.LogError(e.Data);
	}


	public void Dispose()
	{
		logger.LogInformation("Stopping Backend Process...");
		process.Dispose();
		logger.LogInformation("Backend Process stopped successfully");
	}
}
