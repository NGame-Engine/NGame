using System.Windows.Input;
using Avalonia.Media.Imaging;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public class DirectoryContentItemViewModel : ReactiveObject
{
	public string Name { get; set; } = "";
	public string DisplayName => Path.GetFileName(Name);
	public string? FullPath { get; set; }
	public bool IsFolder { get; set; }
	public double ImageSize { get; set; } = 24;

	public Bitmap? Image
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	}

	public ICommand? Open { get; set; }
}
