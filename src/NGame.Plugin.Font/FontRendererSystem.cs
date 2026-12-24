using System.Numerics;
using FontStashSharp;
using NGame.Assets;
using NGame.Ecs;
using NGame.Engine;
using NGame.Rendering;

namespace NGame.Plugin.Font;



internal sealed class FontRendererSystem(
		IAssetProvider assetProvider,
		IEcs ecs,
		FontStashRenderer2 renderer,
		FontTexture2DManager textureManager
) : IComponentChangeListener<FontRenderer>, IRenderPass, IDisposable
{
	private readonly Dictionary<Guid, FontInstance> _instances = [];


	public void Add(Guid entityId, FontRenderer component)
	{
		var fontSystem = new FontSystem();
		SpriteFontBase? spriteFont = null;

		if (component.Font != null)
		{
			var fontBytes = assetProvider.GetData(component.Font.Id);
			fontSystem.AddFont(fontBytes);
			spriteFont = fontSystem.GetFont(component.Size);
		}

		_instances[entityId] = new FontInstance(
				fontSystem,
				spriteFont,
				component.Text,
				new FSColor(
						(byte)component.Color.X,
						(byte)component.Color.Y,
						(byte)component.Color.Z,
						(byte)component.Color.W
				),
				component.Space
		);
	}


	public void Remove(Guid entityId, FontRenderer component)
	{
		if (!_instances.Remove(entityId, out var instance)) return;
		instance.FontSystem.Dispose();
	}


	public void Collect(IRenderFrame frame)
	{
		renderer.BeginFrame(frame);

		foreach (var (entityId, instance) in _instances)
		{
			if (instance.SpriteFont == null) continue;

			var transformMatrix = ecs.HasComponent<Transform>(entityId)
					? ecs.GetOptionalComponent<Transform>(entityId).WorldMatrix
					: Matrix4x4.Identity;
			if (instance.Space == RenderSpace.World)
			{
				transformMatrix = Matrix4x4.CreateScale(1, -1, 1) * transformMatrix;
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
			renderer.Begin();
			instance.SpriteFont.DrawText(
					renderer,
					instance.Text,
					Vector2.Zero,
					instance.Color
			);
			renderer.End();
		}

		renderer.EndFrame();
	}


	public void Dispose()
	{
		foreach (var instance in _instances.Values)
		{
			instance.FontSystem.Dispose();
		}

		_instances.Clear();
		textureManager.Dispose();
		renderer.Dispose();
	}



	private sealed record FontInstance(
			FontSystem FontSystem,
			SpriteFontBase? SpriteFont,
			string Text,
			FSColor Color,
			RenderSpace Space
	);
}
