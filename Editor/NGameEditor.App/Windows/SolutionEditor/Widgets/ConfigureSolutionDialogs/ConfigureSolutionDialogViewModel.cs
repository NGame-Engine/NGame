using System.Windows.Input;
using ReactiveUI;

namespace NGameEditor.App.Windows.SolutionEditor.Widgets.ConfigureSolutionDialogs;



public class ConfigureSolutionDialogViewModel : ReactiveObject
{
	private string _editorProjectPath = "";

	public string EditorProjectPath
	{
		get => _editorProjectPath;
		set => this.RaiseAndSetIfChanged(ref _editorProjectPath, value);
	}
	public ICommand? ChooseProjectPath { get; set; }

	public ICommand? Confirm { get; set; }
}
