using NGame.Engine;
using NGame.Rendering;

namespace NGame.Plugin.MyraUI;



[Component(Discriminator = MyraUIDiscriminators.GuiRenderer)]
public class GuiRenderer
{
	public GuiDefinition? GuiDefinition { get; set; }

	public RenderSpace Space { get; set; } = RenderSpace.Screen;
}
