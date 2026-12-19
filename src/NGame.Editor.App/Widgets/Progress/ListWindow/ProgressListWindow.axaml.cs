using Avalonia.Controls;

namespace NGame.Editor.App.Widgets.Progress.ListWindow;



public partial class ProgressListWindow : Window
{
	public ProgressListWindow()
	{
		InitializeComponent();
		this.Deactivated += (_, _) => this.Hide();
	}
}
