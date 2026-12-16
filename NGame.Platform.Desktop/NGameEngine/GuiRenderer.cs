namespace NGame.Engine;



[Component(Discriminator = "NGame.Desktop.GuiRenderer")]
public class GuiRenderer
{
	public GuiDefinition? GuiDefinition { get; set; }
}
