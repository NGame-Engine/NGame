using System;
using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Launcher.Widgets.SolutionHistoryViews;



public class HistoryEntryViewModel(
	string name,
	string filePath,
	DateTime lastUsed,
	ICommand openSolution
) : ReactiveObject
{
	public string Name => name;
	public string FilePath => filePath;
	public string LastUsed => lastUsed.ToString("u");


	public void OpenSolution()
	{
		openSolution.Execute(null);
	}
}
