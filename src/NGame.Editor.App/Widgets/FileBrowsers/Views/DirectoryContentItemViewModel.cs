using System.Windows.Input;
using Avalonia.Layout;
using Avalonia.Media.Imaging;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public class DirectoryContentItemViewModel : ReactiveObject
{
	public string Name { get; set; } = "";
	public string FullDisplayName => Path.GetFileName(Name);

	public string DisplayName
	{
		get
		{
			var name = FullDisplayName;
			return TruncateName && name.Length > 11 ? $"{name[..10]}..." : name;
		}
	}

	public string? FullPath { get; set; }
	public bool IsFolder { get; set; }

	public bool TruncateName
	{
		get;
		set
		{
			if (field == value) return;
			this.RaiseAndSetIfChanged(ref field, value);
			this.RaisePropertyChanged(nameof(DisplayName));
		}
	}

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

	public double ItemWidth
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = double.NaN;

	public Bitmap? Image
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	}

	public bool IsDropTarget
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	}

	public ICommand? Open { get; set; }
}
