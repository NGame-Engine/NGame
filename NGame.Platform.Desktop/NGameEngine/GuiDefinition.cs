using Myra.Graphics2D.UI;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



[Asset(Discriminator = "NGame.Engine.UserInterface")]
public abstract class GuiDefinition : Asset
{
	public virtual void Setup(Project project) { }
}
