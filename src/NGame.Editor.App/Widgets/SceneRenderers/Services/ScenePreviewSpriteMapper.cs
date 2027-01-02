using System.Numerics;
using NGame.Editor.Core.Preview;
using NGame.Rendering;

namespace NGame.Editor.App.Widgets.SceneRenderers.Services;



internal static class ScenePreviewSpriteMapper
{
	public static SpriteDraw CreateSprite(
		PreviewSprite sprite,
		ITexture2D texture,
		Vector2 cameraCenter,
		int order
	)
	{
		var left = sprite.Left - cameraCenter.X;
		var bottom = sprite.Bottom - cameraCenter.Y;
		var right = sprite.Right - cameraCenter.X;
		var top = sprite.Top - cameraCenter.Y;

		var width = MathF.Max(0f, right - left);
		var height = MathF.Max(0f, top - bottom);

		var transform =
			Matrix4x4.CreateScale(width, height, 1f) *
			Matrix4x4.CreateTranslation(left, bottom, 0f);

		var hasExplicitWidth = sprite.UvWidth > 0;
		var hasExplicitHeight = sprite.UvHeight > 0;
		var uvX = hasExplicitWidth ? sprite.UvX : 0;
		var uvY = hasExplicitHeight ? sprite.UvY : 0;
		var uvWidth = hasExplicitWidth ? sprite.UvWidth : texture.Width;
		var uvHeight = hasExplicitHeight ? sprite.UvHeight : texture.Height;

		var textureRect = new Vector4(
			uvX / (float)texture.Width,
			uvY / (float)texture.Height,
			uvWidth / (float)texture.Width,
			uvHeight / (float)texture.Height
		);

		return new SpriteDraw
		{
			Texture = texture,
			Transform = transform,
			Pivot = Vector2.Zero,
			Color = new Vector4(
				sprite.Color.R / 255f,
				sprite.Color.G / 255f,
				sprite.Color.B / 255f,
				sprite.Color.A / 255f
			),
			TextureRect = textureRect,
			Layer = 0,
			Depth = -order,
		};
	}
}
