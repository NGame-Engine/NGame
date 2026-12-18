using Avalonia.Controls;

namespace NGameEditor.App.Widgets.Progress.ListWindow;



public partial class ProgressListWindow : Window
{
	public ProgressListWindow()
	{
		InitializeComponent();
		this.Deactivated += (_, _) => this.Hide();
	}
}
