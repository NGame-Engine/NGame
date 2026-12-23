using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Launcher.Widgets.ProjectOperationsViews;



public class ProjectOperationsViewModel : ReactiveObject
{
	public ICommand? CreateNewProject
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	}


	public ICommand? OpenExistingProject
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	}
}
