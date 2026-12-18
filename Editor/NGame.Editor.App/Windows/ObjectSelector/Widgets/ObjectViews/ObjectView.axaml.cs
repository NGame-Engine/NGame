using Avalonia.Controls;

namespace NGame.Editor.App.Windows.ObjectSelector.Widgets.ObjectViews;



public partial class ObjectView : UserControl
{
	public ObjectView()
	{
		this.DoubleTapped += (_, _) => DoubleClick.Command?.Execute(null);
		InitializeComponent();
	}
}
