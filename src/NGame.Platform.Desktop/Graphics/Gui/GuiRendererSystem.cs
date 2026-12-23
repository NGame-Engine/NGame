using System.Text;
using Myra.Graphics2D.UI;
using NGame.Assets;
using NGame.Ecs;
using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics.Gui;



internal sealed class GuiRendererSystem(
	IAssetProvider assetProvider
) : IComponentChangeListener<GuiRenderer>
{
	private readonly Dictionary<GuiRenderer, Myra.Graphics2D.UI.Desktop> _desktops = [];


	public void Add(Guid entityId, GuiRenderer component)
	{
		var guiDefinition = component.GuiDefinition;

		var myraProject =
			guiDefinition != null
				? GetMyraProject(guiDefinition)
				: null;

		var desktop = new Myra.Graphics2D.UI.Desktop();
		desktop.Root = myraProject?.Root;

		_desktops.Add(component, desktop);
	}


	private Project GetMyraProject(GuiDefinition guiDefinition)
	{
		var myraAssetId = guiDefinition.Id;
		var myraBytes = assetProvider.GetData(myraAssetId);
		var myraText = Encoding.UTF8.GetString(myraBytes);
		var myraProject = Project.LoadFromXml(myraText);
		guiDefinition.Setup(myraProject);
		return myraProject;
	}


	public void Remove(Guid entityId, GuiRenderer component)
	{
		_desktops.Remove(component);
	}


	public void Draw()
	{
		foreach (var desktop in _desktops.Values)
		{
			desktop.Render();
		}
	}


	public void Destroy()
	{
		foreach (var desktop in _desktops.Values)
		{
			desktop.Dispose();
		}
	}
}
