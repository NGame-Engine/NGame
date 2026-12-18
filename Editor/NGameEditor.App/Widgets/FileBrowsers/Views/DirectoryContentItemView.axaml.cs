using Avalonia.Controls;

namespace NGameEditor.App.Widgets.FileBrowsers.Views;



public partial class DirectoryContentItemView : UserControl
{
	public DirectoryContentItemView()
	{
		this.DoubleTapped += (_, _) => DoubleClick.Command?.Execute(null);
		InitializeComponent();
	}
}
