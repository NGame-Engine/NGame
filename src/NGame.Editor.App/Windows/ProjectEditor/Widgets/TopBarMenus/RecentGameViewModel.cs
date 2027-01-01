using System.Windows.Input;

namespace NGame.Editor.App.Windows.ProjectEditor.Widgets.TopBarMenus;



public class RecentGameViewModel(
	string name,
	string filePath,
	ICommand open
)
{
	public string Name { get; } = name;
	public string FilePath { get; } = filePath;
	public ICommand Open { get; } = open;
}
