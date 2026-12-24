using NGame.Engine;
using NGame.Rendering;

namespace NGame.Plugin.ImGui.NET;



[Component(Discriminator = ImGuiDiscriminators.ImGuiRenderer)]
public class ImGuiRenderer
{
	public RenderSpace Space { get; set; } = RenderSpace.Screen;
}
