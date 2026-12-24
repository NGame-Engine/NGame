namespace NGame.Engine;



[Asset(Discriminator = BuiltInDiscriminators.Palette)]
public class Palette : Asset
{
	public List<Color32> Colors { get; set; } = [];
}
