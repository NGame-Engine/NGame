using ReactiveUI;

namespace NGameEditor.App.Windows.About.AboutWindows;



public class AboutWindowViewModel : ReactiveObject
{
	public string Version => $"{GetType().Assembly.GetName().Version!}";
}
