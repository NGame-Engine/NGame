using System.Windows.Input;

namespace NGame.Editor.App.Windows.ProjectEditor.Widgets.TopBarMenus;



public class SwitchProjectViewModel(
	string name,
	bool isActive,
	ICommand select
)
{
	public string Name { get; } = name;
	public bool IsActive { get; } = isActive;
	public ICommand Select { get; } = select;
}
