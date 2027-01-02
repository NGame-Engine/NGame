using System.Numerics;
using AwesomeAssertions;
using NGame.Editor.App.Widgets.SceneRenderers.Services;
using NGame.Editor.Core.Preview;
using NGame.Rendering;

namespace NGame.Editor.App.Tests.Rendering;



public class ScenePreviewSpriteMapperTests
{
	private static readonly PreviewSprite Sprite = new(
		"texture.png",
		1f,
		2f,
		3f,
		4f,
		4,
		8,
		16,
		12,
		new PreviewColor(255, 128, 0, 64)
	);


	[Fact]
	public void CreateSprite_MapsWorldBoundsToUnitQuadTransform()
	{
		var draw = ScenePreviewSpriteMapper.CreateSprite(
			Sprite,
			new FakeTexture(32, 32),
			new Vector2(1f, 1f),
			0
		);

		Vector3.Transform(new Vector3(0f, 0f, 0f), draw.Transform)
			.Should()
			.Be(new Vector3(0f, 1f, 0f));
		Vector3.Transform(new Vector3(1f, 1f, 0f), draw.Transform)
			.Should()
			.Be(new Vector3(2f, 3f, 0f));
		draw.Pivot.Should().Be(Vector2.Zero);
	}


	[Fact]
	public void CreateSprite_ConvertsPixelsColorAndOrder()
	{
		var texture = new FakeTexture(32, 32);

		var draw = ScenePreviewSpriteMapper.CreateSprite(
			Sprite,
			texture,
			Vector2.Zero,
			3
		);

		draw.Texture.Should().BeSameAs(texture);
		draw.TextureRect.Should().Be(new Vector4(4f / 32f, 8f / 32f, 16f / 32f, 12f / 32f));
		draw.Color.Should().Be(new Vector4(1f, 128f / 255f, 0f, 64f / 255f));
		draw.Layer.Should().Be(0);
		draw.Depth.Should().Be(-3f);
	}


	[Fact]
	public void CreateSprite_UsesWholeTextureWhenUvSizeIsMissing()
	{
		var sprite = Sprite with { UvX = 7, UvY = 7, UvWidth = 0, UvHeight = 0 };

		var draw = ScenePreviewSpriteMapper.CreateSprite(
			sprite,
			new FakeTexture(32, 16),
			Vector2.Zero,
			0
		);

		draw.TextureRect.Should().Be(new Vector4(0f, 0f, 1f, 1f));
	}



	private sealed class FakeTexture(
		int width,
		int height
	) : ITexture2D
	{
		public int Width { get; } = width;
		public int Height { get; } = height;
		public TextureFormat Format => TextureFormat.Rgba8;

		public void Dispose() { }
	}
}
