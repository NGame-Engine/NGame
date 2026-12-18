using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Windows.Launcher.Data;
using NGame.Editor.App.Windows.Launcher.Services;
using NGame.Editor.Core.Projects;
using NGame.Editor.Core.Results;

namespace NGame.Editor.App.Solutions;



/// <summary>
/// Holds the game the editor is working on. Loading builds the solution and
/// loads its assemblies, so the editor sees the same types the game uses.
/// </summary>
public interface ISolutionSessionProvider
{
	ISolutionSession? Current { get; }

	event Action<ISolutionSession>? Started;
	event Action? Stopped;

	Task Load(SolutionId solutionId);
	void Close();
}



public sealed class SolutionSessionProvider(
	ISolutionSessionFactory sessionFactory,
	ISolutionUsageRepository usageRepository,
	IEditorProcessService processService,
	IEditorLogger editorLogger,
	ILogger<SolutionSessionProvider> logger
) : ISolutionSessionProvider, IDisposable
{
	public ISolutionSession? Current { get; private set; }

	public event Action<ISolutionSession>? Started;
	public event Action? Stopped;


	public async Task Load(SolutionId solutionId)
	{
		Close();

		using var process = processService.ShowProcess("Building the solution...");

		var mainProjectPath = usageRepository.Get(solutionId)?.MainProjectPath;

		var result = await sessionFactory.Create(
			solutionId.SolutionFilePath.PathExport,
			mainProjectPath,
			line => logger.LogInformation("{Line}", line)
		);

		if (!result.TryGetValue(out var session))
		{
			foreach (var error in result.Errors)
			{
				editorLogger.LogError(error.Title, error.Description);
			}

			return;
		}

		Current = session;
		logger.LogInformation(
			"Loaded {Projects} projects with {Assets} asset types and {Components} component types",
			session.Layout.Projects.Count,
			session.Types.AssetTypes.Count,
			session.Types.ComponentTypes.Count
		);

		Started?.Invoke(session);
	}


	public void Close()
	{
		var session = Current;
		Current = null;
		if (session == null) return;

		Stopped?.Invoke();
		session.Dispose();
	}


	public void Dispose() => Close();
}
