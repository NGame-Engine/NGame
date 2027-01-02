using System.Reactive.Subjects;
using ErrorOr;
using Microsoft.Extensions.Logging;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Windows.Launcher.Data;
using NGame.Editor.App.Windows.Launcher.Services;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.App.Solutions;



public interface ISolutionSessionProvider
{
	ISolutionSession? Current { get; }

	IObservable<ISolutionSession?> CurrentChanged { get; }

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
	private readonly BehaviorSubject<ISolutionSession?> _current = new(null);

	public ISolutionSession? Current => _current.Value;

	public IObservable<ISolutionSession?> CurrentChanged => _current;


	public async Task Load(SolutionId solutionId)
	{
		Close();

		using var process = processService.ShowProcess("Building the solution...");

		var mainProjectPath = usageRepository.Get(solutionId)?.MainProjectPath;

		try
		{
			var result = await sessionFactory.Create(
				solutionId.SolutionFilePath.PathExport,
				mainProjectPath
			);

			if (result.IsError)
			{
				result.Errors.ForEach(error =>
					editorLogger.LogError(error.Code, error.Description));
				return;
			}

			var session = result.Value;
			if (session.MainProject is { } mainProject)
			{
				var storedMainProject = session.Layout.ToStoredPath(mainProject);
				if (!string.Equals(
						mainProjectPath,
						storedMainProject,
						StringComparison.OrdinalIgnoreCase
					))
				{
					usageRepository.SetMainProject(solutionId, storedMainProject);
				}
			}

			logger.LogInformation(
				"Loaded {Projects} projects with {Assets} asset types and {Components} component types",
				session.Layout.Projects.Count,
				session.Types.AssetTypes.Count,
				session.Types.ComponentTypes.Count
			);

			_current.OnNext(session);
		}
		catch (Exception e)
		{
			logger.LogError(e, "Unable to load solution {Solution}", solutionId);
			editorLogger.LogError("Unable to load solution", e.Message);
		}
	}


	public void Close()
	{
		var session = Current;
		if (session == null) return;

		_current.OnNext(null);
		session.Dispose();
	}


	public void Dispose() => Close();
}
