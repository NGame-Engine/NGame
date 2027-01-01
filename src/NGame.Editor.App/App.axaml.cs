using Avalonia;
using Avalonia.Markup.Xaml;

namespace NGame.Editor.App;



public class App : Application
{
	public override void Initialize()
	{
		AvaloniaXamlLoader.Load(this);
	}
}
