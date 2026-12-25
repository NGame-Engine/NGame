using Avalonia.Controls;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public partial class DirectoryContentItemView : UserControl
{
	public DirectoryContentItemView()
	{
		InitializeComponent();
		DoubleTapped += (_, _) =>
			(DataContext as DirectoryContentItemViewModel)?.Open?.Execute(null);
	}
}
