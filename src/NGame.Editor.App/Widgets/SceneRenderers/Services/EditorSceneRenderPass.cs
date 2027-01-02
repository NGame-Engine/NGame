using System.Numerics;
using NGame.Editor.App.Widgets.SceneRenderers.Views;
using NGame.Rendering;
using StbImageSharp;

namespace NGame.Editor.App.Widgets.SceneRenderers.Services;



internal sealed class EditorSceneRenderPass(
	SceneRenderViewModel viewModel,
	ITextureFactory textureFactory
) : IRenderPass
{
	private readonly Dictionary<string, ITexture2D?> _textures =
		new(StringComparer.Ordinal);


	public void Collect(IRenderFrame frame)
	{
		var preview = viewModel.Preview;
		if (preview is null || preview.ViewWidth <= 0f) return;

		var cameraCenter = new Vector2(
			preview.CenterX + viewModel.CameraOffset.X,
			preview.CenterY + viewModel.CameraOffset.Y
		);

		for (var index = 0; index < preview.Sprites.Count; index++)
		{
			var sprite = preview.Sprites[index];
			var texture = GetTexture(sprite.TextureFilePath);
			if (texture is null) continue;

			frame.Draw(
				ScenePreviewSpriteMapper.CreateSprite(
					sprite,
					texture,
					cameraCenter,
					index
				)
			);
		}
	}


	public void ClearTextures()
	{
		foreach (var texture in _textures.Values)
		{
			texture?.Dispose();
		}

		_textures.Clear();
	}


	private ITexture2D? GetTexture(string filePath)
	{
		if (_textures.TryGetValue(filePath, out var cached)) return cached;

		ITexture2D? texture = null;
		try
		{
			var bytes = File.ReadAllBytes(filePath);
			var image = ImageResult.FromMemory(
				bytes,
				ColorComponents.RedGreenBlueAlpha
			);
			texture = textureFactory.CreateTexture(
				image.Width,
				image.Height,
				TextureFormat.Rgba8,
				image.Data,
				SamplerFilter.Linear,
				SamplerFilter.Linear,
				WrapMode.ClampToEdge,
				WrapMode.ClampToEdge,
				false
			);
		}
		catch (Exception e) when (
			e is IOException or
			UnauthorizedAccessException or
			ArgumentException or
			InvalidOperationException
		)
		{
			// A missing or unreadable texture leaves a hole in the preview.
		}

		_textures[filePath] = texture;
		return texture;
	}
}
