using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Launcher.Widgets.ProjectOperationsViews;



public class ProjectOperationsViewModel : ReactiveObject
{
	private ICommand? _createNewProject;

	public ICommand? CreateNewProject
	{
		get => _createNewProject;
		set => this.RaiseAndSetIfChanged(ref _createNewProject, value);
	}


	private ICommand? _openExistingProject;

	public ICommand? OpenExistingProject
	{
		get => _openExistingProject;
		set => this.RaiseAndSetIfChanged(ref _openExistingProject, value);
	}
}
