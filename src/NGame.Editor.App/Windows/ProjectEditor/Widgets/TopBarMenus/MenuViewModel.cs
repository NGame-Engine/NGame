using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Windows.ProjectEditor.Widgets.TopBarMenus;



public class MenuViewModel : ReactiveObject
{
	public ICommand? SaveScene { get; set; }
	public ICommand? ReloadProject { get; set; }
	public ICommand? OpenProjectSettings { get; set; }
	public ICommand? OpenAboutWindow { get; set; }
	public ICommand? OpenDocumentation { get; set; }
}
