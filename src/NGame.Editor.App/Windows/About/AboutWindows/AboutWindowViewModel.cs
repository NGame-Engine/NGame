using ReactiveUI;

namespace NGame.Editor.App.Windows.About.AboutWindows;



public class AboutWindowViewModel : ReactiveObject
{
	public string Version => $"{GetType().Assembly.GetName().Version!}";
}
