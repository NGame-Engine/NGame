using System.Windows.Input;
using Avalonia.Layout;
using Avalonia.Media.Imaging;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public class DirectoryContentItemViewModel : ReactiveObject
{
	public string Name { get; set; } = "";
	public string DisplayName => Path.GetFileName(Name);
	public string? FullPath { get; set; }
	public bool IsFolder { get; set; }

	public double ImageSize
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = 24;

	public Orientation ItemOrientation
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = Orientation.Vertical;

	public Bitmap? Image
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	}

	public ICommand? Open { get; set; }
}
