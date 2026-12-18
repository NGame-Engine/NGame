using System;
using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Launcher.Widgets.ProjectHistoryViews;



public class HistoryEntryViewModel(
	string name,
	string filePath,
	DateTime lastUsed,
	ICommand openProject
) : ReactiveObject
{
	public string Name => name;
	public string FilePath => filePath;
	public string LastUsed => lastUsed.ToString("u");


	public void OpenProject()
	{
		openProject.Execute(null);
	}
}
