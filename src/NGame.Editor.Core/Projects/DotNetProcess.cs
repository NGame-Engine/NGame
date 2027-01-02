using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.Logging;

namespace NGame.Editor.Core.Projects;



internal sealed record DotNetProcessResult(int ExitCode, string Output)
{
	public bool IsSuccess => ExitCode == 0;
}



internal class DotNetProcess(ILogger<DotNetProcess> logger)
{
	public async Task<DotNetProcessResult> Run(
		IReadOnlyList<string> arguments,
		string workingDirectory,
		CancellationToken ct
	)
	{
		using var process = new Process();
		process.StartInfo = new ProcessStartInfo
		{
			FileName = "dotnet",
			WorkingDirectory = NormalizePath(workingDirectory),
			CreateNoWindow = true,
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
		};

		foreach (var argument in arguments)
		{
			process.StartInfo.ArgumentList.Add(NormalizePath(argument));
		}

		var output = new StringBuilder();

		process.OutputDataReceived += (_, e) => Append(e.Data);
		process.ErrorDataReceived += (_, e) => Append(e.Data);

		process.Start();
		process.BeginOutputReadLine();
		process.BeginErrorReadLine();

		await process.WaitForExitAsync(ct);

		return new DotNetProcessResult(process.ExitCode, output.ToString());


		void Append(string? line)
		{
			if (line == null) return;

			lock (output)
			{
				output.AppendLine(line);
			}

			logger.LogInformation(line);
		}
	}


	internal static string NormalizePath(string value)
	{
		if (!value.StartsWith(@"\\?\", StringComparison.Ordinal)) return value;

		var withoutPrefix = value[4..];
		return withoutPrefix.StartsWith(@"UNC\", StringComparison.Ordinal)
			? @"\\" + withoutPrefix[4..]
			: withoutPrefix;
	}
}
