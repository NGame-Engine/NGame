using Avalonia.Controls;

namespace NGameEditor.App.Windows.ObjectSelector.Widgets.ObjectViews;



public partial class ObjectView : UserControl
{
	public ObjectView()
	{
		this.DoubleTapped += (_, _) => DoubleClick.Command?.Execute(null);
		InitializeComponent();
	}
}
