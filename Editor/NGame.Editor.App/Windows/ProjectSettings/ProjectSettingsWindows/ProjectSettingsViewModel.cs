using System;
using System.Collections.Generic;
using System.Linq;
using NGame.Editor.Core.Projects;
using ReactiveUI;

namespace NGame.Editor.App.Windows.ProjectSettings.ProjectSettingsWindows;



public class ProjectSettingsViewModel : ReactiveObject
{
	private readonly Action<string?> _mainProjectChanged;

	private SolutionProjectChoiceViewModel? _mainProject;


	public ProjectSettingsViewModel(
		SolutionLayout layout,
		string? mainProjectPath,
		Action<string?> mainProjectChanged
	)
	{
		_mainProjectChanged = mainProjectChanged;

		Projects = layout.Projects
			.Select(x => new SolutionProjectChoiceViewModel(layout, x))
			.ToList();

		var mainProject = mainProjectPath is null
			? layout.OnlyExecutableProject
			: layout.FindProject(mainProjectPath);

		_mainProject = Projects.FirstOrDefault(x => x.Project == mainProject);
	}


	public IReadOnlyList<SolutionProjectChoiceViewModel> Projects { get; }

	public SolutionProjectChoiceViewModel? MainProject
	{
		get => _mainProject;
		set
		{
			this.RaiseAndSetIfChanged(ref _mainProject, value);
			_mainProjectChanged(value is null ? null : value.StoredPath);
		}
	}
}



public class SolutionProjectChoiceViewModel(
	SolutionLayout layout,
	SolutionProject project
)
{
	public SolutionProject Project => project;

	public string Name => project.Name;

	public bool StartsTheGame => project.ProducesExecutable;

	public string StoredPath => layout.ToStoredPath(project);
}
