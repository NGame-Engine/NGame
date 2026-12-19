using Avalonia.Controls;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public partial class DirectoryContentItemView : UserControl
{
	public DirectoryContentItemView()
	{
		this.DoubleTapped += (_, _) => DoubleClick.Command?.Execute(null);
		InitializeComponent();
	}
}
