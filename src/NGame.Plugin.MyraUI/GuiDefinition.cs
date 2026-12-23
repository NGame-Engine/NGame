using Myra.Graphics2D.UI;
using NGame.Engine;

namespace NGame.Plugin.MyraUI;



[Asset(Discriminator = MyraUIDiscriminators.GuiDefinition)]
public abstract class GuiDefinition : Asset
{
	public virtual void Setup(Project project) { }
}
