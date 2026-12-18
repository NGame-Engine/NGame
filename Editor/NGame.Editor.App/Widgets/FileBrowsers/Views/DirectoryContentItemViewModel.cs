using System.IO;
using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public class DirectoryContentItemViewModel : ReactiveObject
{
	public string Name { get; set; } = "";
	public string DisplayName => Path.GetFileName(Name);
	public string? FullPath { get; set; }
	public bool IsFolder { get; set; }
	public string Icon { get; set; } = "❔";
	public ICommand? Open { get; set; }
}
