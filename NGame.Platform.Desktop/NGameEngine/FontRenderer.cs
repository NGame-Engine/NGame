namespace NGame.Engine;



[Component(Discriminator = "NGame.Platform.Desktop.FontRenderer")]
public class FontRenderer
{
	public Font? Font { get; set; }
	public int Size { get; set; }
}
