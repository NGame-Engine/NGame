using Myra.Graphics2D.UI;
using NGame.Engine;
using NGame.Plugin.MyraUI;

namespace NGame.Platform.Desktop.Demo.Gui;



[Component(Discriminator = "MyGui")]
public class MyGui : Script
{
	public override void OnEnable()
	{
		var guiRenderer = Components.Get<GuiRenderer>();
		var project = guiRenderer.Project!;
		var rootWidget = project.Root;
		var button = rootWidget.FindChildById<Button>("TheButton");
		button.Click += (_, _) => Console.WriteLine("CLICK");
	}
}
