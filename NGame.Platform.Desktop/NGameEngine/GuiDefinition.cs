using Myra.Graphics2D.UI;

namespace NGame.Engine;



[Asset(Discriminator = "NGame.Engine.UserInterface")]
public abstract class GuiDefinition : Asset
{
	public virtual void Setup(Project project) { }
}
