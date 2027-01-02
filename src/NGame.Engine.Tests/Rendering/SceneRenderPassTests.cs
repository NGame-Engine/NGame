using System.Numerics;
using AwesomeAssertions;
using NGame.Assets;
using NGame.Rendering;
using NSubstitute;

namespace NGame.Engine.Tests.Rendering;



public class SceneRenderPassTests
{
	[Fact]
	public void Collect_AddsSpriteDrawFromComponents()
	{
		using var context = SceneTestContext.Create();
		var texture = new Texture { Id = Guid.NewGuid() };
		var atlas = new TextureAtlas
		{
			Id = Guid.NewGuid(),
			Texture = texture,
			Sprites = [new Sprite("hero", new IntVector4(1, 2, 4, 5))],
		};
		context.AddEntity(
			new Transform(),
			new SpriteRenderer
			{
				TextureAtlas = atlas,
				SpriteName = "hero",
				Color = new Color32(128, 0, 255, 255),
				Pivot = new Vector2(0.25f, 0.75f),
			},
			new RenderLayer { Layer = 2 }
		);
		context.UpdateTransforms();
		using var cache = CreateCache(texture, out var factory);
		var pass = new SceneRenderPass(context.Ecs, cache);
		var frame = new RecordingFrame();

		pass.Collect(frame);

		frame.Sprites.Should().ContainSingle();
		var draw = frame.Sprites[0];
		draw.Texture.Should().BeSameAs(factory.LastTexture);
		draw.Transform.Should().Be(Matrix4x4.Identity);
		draw.Pivot.Should().Be(new Vector2(0.25f, 0.75f));
		draw.Color.Should().Be(new Vector4(128f / 255f, 0f, 1f, 1f));
		draw.TextureRect.Should().Be(new Vector4(1f / 8f, 2f / 8f, 4f / 8f, 5f / 8f));
		draw.Layer.Should().Be(2);
		draw.Depth.Should().Be(0f);
	}


	[Fact]
	public void Collect_AddsTileMapDrawFromComponents()
	{
		using var context = SceneTestContext.Create();
		var texture = new Texture { Id = Guid.NewGuid() };
		context.AddEntity(
			new Transform(),
			new TileMapRenderer
			{
				RectangleSize = new IntVector2(2, 1),
				Tiles =
				[
					new Tile
					{
						GridPosition = new IntVector2(0, 0),
						Texture = texture,
						UvPosition = new IntVector2(1, 2),
					},
					new Tile
					{
						GridPosition = new IntVector2(1, 0),
						Texture = texture,
						UvPosition = new IntVector2(5, 6),
					},
				],
			},
			new RenderLayer { Layer = 4 }
		);
		context.UpdateTransforms();
		using var cache = CreateCache(texture, out var factory);
		var pass = new SceneRenderPass(context.Ecs, cache);
		var frame = new RecordingFrame();

		pass.Collect(frame);

		frame.TileMaps.Should().ContainSingle();
		var draw = frame.TileMaps[0];
		draw.Texture.Should().BeSameAs(factory.LastTexture);
		draw.Transform.Should().Be(Matrix4x4.Identity);
		draw.RectangleSize.Should().Be(new Vector2(2, 1));
		draw.Layer.Should().Be(4);
		draw.Depth.Should().Be(0f);
		draw.Tiles.ToArray().Should().Equal(
			new TileMapTile
			{
				GridPosition = new Vector2(0, 0),
				UvPosition = new Vector2(1, 2),
			},
			new TileMapTile
			{
				GridPosition = new Vector2(1, 0),
				UvPosition = new Vector2(5, 6),
			}
		);
	}


	[Fact]
	public void Collect_RejectsDuplicateTilePositions()
	{
		using var context = SceneTestContext.Create();
		var texture = new Texture { Id = Guid.NewGuid() };
		context.AddEntity(
			new Transform(),
			new TileMapRenderer
			{
				RectangleSize = new IntVector2(2, 1),
				Tiles =
				[
					new Tile
					{
						GridPosition = new IntVector2(0, 0),
						Texture = texture,
					},
					new Tile
					{
						GridPosition = new IntVector2(0, 0),
						Texture = texture,
					},
				],
			}
		);
		context.UpdateTransforms();
		using var cache = CreateCache(texture, out _);
		var pass = new SceneRenderPass(context.Ecs, cache);
		var frame = new RecordingFrame();

		var act = () => pass.Collect(frame);

		act.Should().Throw<InvalidOperationException>();
	}


	private static AssetTextureCache CreateCache(
		Texture texture,
		out RecordingTextureFactory factory
	)
	{
		var assetProvider = Substitute.For<IAssetProvider>();
		assetProvider.GetData(texture.Id).Returns([1, 2, 3]);
		factory = new RecordingTextureFactory();
		return new AssetTextureCache(
			assetProvider,
			factory,
			new FakeImageDecoder()
		);
	}



	private sealed class RecordingFrame : IRenderFrame
	{
		public Vector2 ViewportSize { get; init; } = new(800, 600);
		public Matrix4x4 CameraView { get; init; } = Matrix4x4.Identity;
		public Matrix4x4 CameraViewProjection { get; init; } = Matrix4x4.Identity;
		public List<SpriteDraw> Sprites { get; } = [];
		public List<TileMapDraw> TileMaps { get; } = [];


		public void Draw(in TriangleDraw draw) { }
		public void Draw(in SpriteDraw draw) => Sprites.Add(draw);
		public void Draw(in TileMapDraw draw) => TileMaps.Add(draw);
	}
}
