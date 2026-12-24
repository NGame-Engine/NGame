using System.Text;
using Myra.Graphics2D.UI;
using NGame.Assets;
using NGame.Ecs;
using NGame.Engine;
using NGame.Rendering;

namespace NGame.Plugin.MyraUI;



internal sealed class GuiRendererSystem(
		IAssetProvider assetProvider,
		IEcs ecs,
		MyraRenderer renderer,
		MyraTexture2DManager textureManager
) : IComponentChangeListener<GuiRenderer>, IRenderPass, IDisposable
{
	private readonly Dictionary<Guid, GuiInstance> _instances = [];


	public void Add(Guid entityId, GuiRenderer component)
	{
		var desktop = new Myra.Graphics2D.UI.Desktop();

		if (component.GuiDefinition != null)
		{
			var project = LoadProject(component.GuiDefinition);
			desktop.Root = project.Root;
		}

		_instances[entityId] = new GuiInstance(
				desktop,
				component.Space is RenderSpace.World or RenderSpace.Screen
						? component.Space
						: RenderSpace.Screen
		);
	}


	public void Remove(Guid entityId, GuiRenderer component)
	{
		if (!_instances.Remove(entityId, out var instance)) return;
		instance.Desktop.Dispose();
	}


	public void Collect(IRenderFrame frame)
	{
		renderer.BeginFrame(frame);

		foreach (var (entityId, instance) in _instances)
		{
			var transformMatrix = ecs.HasComponent<Transform>(entityId)
					? ecs.GetOptionalComponent<Transform>(entityId).WorldMatrix
					: System.Numerics.Matrix4x4.Identity;
			if (instance.Space == RenderSpace.World)
			{
				transformMatrix =
						System.Numerics.Matrix4x4.CreateScale(1, -1, 1) * transformMatrix;
			}

			var layer = ecs.GetOptionalComponent<RenderLayer>(entityId).Layer;
			var depth = instance.Space == RenderSpace.World
					? frame.GetDepth(transformMatrix.Translation)
					: 0f;

			renderer.SetContext(
					layer,
					depth,
					instance.Space,
					transformMatrix
			);
			instance.Desktop.Render();
		}

		renderer.EndFrame();
	}


	public void Dispose()
	{
		foreach (var instance in _instances.Values)
		{
			instance.Desktop.Dispose();
		}

		_instances.Clear();
		textureManager.Dispose();
		renderer.Dispose();
	}


	private Project LoadProject(GuiDefinition guiDefinition)
	{
		var bytes = assetProvider.GetData(guiDefinition.Id);
		var xml = Encoding.UTF8.GetString(bytes);
		var project = Project.LoadFromXml(xml);
		guiDefinition.Setup(project);
		return project;
	}



	private sealed record GuiInstance(
			Myra.Graphics2D.UI.Desktop Desktop,
			RenderSpace Space
	);
}
