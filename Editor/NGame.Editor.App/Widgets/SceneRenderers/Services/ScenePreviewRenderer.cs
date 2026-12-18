using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using NGame.Engine;
using NGame.Editor.App.Widgets.SceneRenderers.Views;
using NGame.Editor.Core.Preview;

namespace NGame.Editor.App.Widgets.SceneRenderers.Services;



/// <summary>
/// Draws the prefab preview. Sprites are placed with the engine's transform
/// math, so what the editor shows lines up with what the game renders.
/// </summary>
public class ScenePreviewRenderer(SceneRenderViewModel viewModel) : Control
{
	private readonly Dictionary<string, Bitmap?> _textures = [];


	public override void Render(DrawingContext context)
	{
		var bounds = Bounds;
		context.FillRectangle(Brushes.Black, bounds);

		var preview = viewModel.Preview;
		if (preview == null || preview.ViewWidth <= 0) return;

		var pixelsPerUnit = bounds.Width / preview.ViewWidth;
		if (pixelsPerUnit <= 0) return;

		var centerX = preview.CenterX + viewModel.CameraOffset.X;
		var centerY = preview.CenterY + viewModel.CameraOffset.Y;

		foreach (var sprite in preview.Sprites)
		{
			DrawSprite(context, sprite, bounds, pixelsPerUnit, centerX, centerY);
		}
	}


	protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
	{
		base.OnDetachedFromVisualTree(e);

		foreach (var texture in _textures.Values)
		{
			texture?.Dispose();
		}

		_textures.Clear();
	}


	private void DrawSprite(
		DrawingContext context,
		PreviewSprite sprite,
		Rect bounds,
		double pixelsPerUnit,
		float centerX,
		float centerY
	)
	{
		var texture = LoadTexture(sprite.TextureFilePath);
		if (texture == null) return;

		var destination = new Rect(
			((sprite.Left - centerX) * pixelsPerUnit) + (bounds.Width / 2),
			(bounds.Height / 2) - ((sprite.Top - centerY) * pixelsPerUnit),
			(sprite.Right - sprite.Left) * pixelsPerUnit,
			(sprite.Top - sprite.Bottom) * pixelsPerUnit
		);

		if (destination.Width <= 0 || destination.Height <= 0) return;

		var source = GetSourceRectangle(sprite, texture);

		using var opacity = context.PushOpacity(sprite.Color.A / 255.0);
		context.DrawImage(texture, source, destination);
	}


	private static Rect GetSourceRectangle(PreviewSprite sprite, Bitmap texture)
	{
		var pixelWidth = texture.PixelSize.Width;
		var pixelHeight = texture.PixelSize.Height;

		var uvWidth = sprite.UvWidth <= 0 ? pixelWidth : sprite.UvWidth;
		var uvHeight = sprite.UvHeight <= 0 ? pixelHeight : sprite.UvHeight;

		// Texture coordinates point up, the bitmap's own coordinates point down.
		var top = pixelHeight - sprite.UvY - uvHeight;

		var scale = texture.Size.Width / pixelWidth;

		return new Rect(
			sprite.UvX * scale,
			top * scale,
			uvWidth * scale,
			uvHeight * scale
		);
	}


	private Bitmap? LoadTexture(string filePath)
	{
		if (_textures.TryGetValue(filePath, out var cached)) return cached;

		Bitmap? texture = null;
		try
		{
			texture = new Bitmap(filePath);
		}
		catch (Exception e) when (e is System.IO.IOException or ArgumentException)
		{
			// A missing or unreadable texture leaves a hole in the preview.
		}

		_textures[filePath] = texture;
		return texture;
	}
}
