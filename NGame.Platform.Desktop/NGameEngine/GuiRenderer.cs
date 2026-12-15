#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



[Component(Discriminator = "NGame.Desktop.GuiRenderer")]
public class GuiRenderer
{
	public GuiDefinition? GuiDefinition { get; set; }
}
