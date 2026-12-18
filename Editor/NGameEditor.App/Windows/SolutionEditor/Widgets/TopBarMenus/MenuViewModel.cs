using System.Windows.Input;
using ReactiveUI;

namespace NGameEditor.App.Windows.SolutionEditor.Widgets.TopBarMenus;



public class MenuViewModel : ReactiveObject
{
	public ICommand? SaveScene { get; set; }
	public ICommand? OpenAboutWindow { get; set; }
	public ICommand? OpenDocumentation { get; set; }
}
