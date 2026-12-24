using Myra.Graphics2D.UI;
using NGame.Plugin.MyraUI;

namespace NGame.Platform.Desktop.Demo.Gui;



public class GameGui : GuiDefinition
{
	public override void Setup(Project project)
	{
		var rootWidget = project.Root;
		var button = rootWidget.FindChildById<Button>("TheButton");
		button.Click += (_, _) => Console.WriteLine("CLICK");
	}
}
