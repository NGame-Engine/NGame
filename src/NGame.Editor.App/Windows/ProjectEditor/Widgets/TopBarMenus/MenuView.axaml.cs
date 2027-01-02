using Avalonia.Controls;
using Avalonia.Interactivity;

namespace NGame.Editor.App.Windows.ProjectEditor.Widgets.TopBarMenus;



public partial class MenuView : UserControl
{
	private const int StaticOpenGameItemCount = 2;


	public MenuView()
	{
		InitializeComponent();
	}


	private void OnSwitchProjectSubmenuOpened(object? sender, RoutedEventArgs e)
	{
		if (sender is not MenuItem switchProjectMenuItem) return;
		if (switchProjectMenuItem.DataContext is not MenuViewModel viewModel) return;

		switchProjectMenuItem.Items.Clear();

		foreach (var project in viewModel.ExecutableProjects)
		{
			switchProjectMenuItem.Items.Add(
				new MenuItem
				{
					Header = project.IsActive ? $"✓ {project.Name}" : project.Name,
					Command = project.Select,
					IsEnabled = !project.IsActive,
				}
			);
		}
	}


	private void OnOpenGameSubmenuOpened(object? sender, RoutedEventArgs e)
	{
		if (sender is not MenuItem openGameMenuItem) return;
		if (openGameMenuItem.DataContext is not MenuViewModel viewModel) return;

		while (openGameMenuItem.Items.Count > StaticOpenGameItemCount)
		{
			openGameMenuItem.Items.RemoveAt(openGameMenuItem.Items.Count - 1);
		}

		foreach (var recentGame in viewModel.RecentGames)
		{
			var recentGameMenuItem = new MenuItem
			{
				Header = recentGame.Name,
				Command = recentGame.Open,
			};
			ToolTip.SetTip(recentGameMenuItem, recentGame.FilePath);
			openGameMenuItem.Items.Add(recentGameMenuItem);
		}
	}
}
