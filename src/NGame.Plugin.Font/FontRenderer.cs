using NGame.Engine;
using NGame.Rendering;

namespace NGame.Plugin.Font;



[Component(Discriminator = FontDiscriminators.FontRenderer)]
public class FontRenderer
{
	public Font? Font { get; set; }
	public int Size { get; set; }
	public string Text { get; set; } = "";
	public IntVector4 Color { get; set; } = new(255);
	public RenderSpace Space { get; set; } = RenderSpace.Screen;
}
