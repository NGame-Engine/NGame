#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



[Component(Discriminator = "NGame.Platform.Desktop.FontRenderer")]
public class FontRenderer
{
	public Font? Font { get; set; }
	public int Size { get; set; }
}
