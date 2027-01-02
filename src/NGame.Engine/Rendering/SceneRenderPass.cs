using System.Numerics;
using NGame.Ecs;
using NGame.Engine;

namespace NGame.Rendering;



/// <summary>
/// Gathers ECS sprite and tilemap components into neutral draw commands.
/// Register this pass with the platform renderer alongside plugin passes.
/// </summary>
public sealed class SceneRenderPass(
	IEcs ecs,
	AssetTextureCache textures
) : IRenderPass
{
	private static readonly Vector3[] LocalCorners =
		[new(0f, 0f, 0f), new(1f, 0f, 0f), new(0f, 1f, 0f), new(1f, 1f, 0f)];


	public void Collect(IRenderFrame frame)
	{
		var frustum = Frustum.FromViewProjection(frame.CameraViewProjection);
		var spriteQuery = new CollectSprites(this, frame, frustum);
		ecs.Execute<CollectSprites, Transform, SpriteRenderer>(ref spriteQuery);

		var tileMapQuery = new CollectTileMaps(this, frame);
		ecs.Execute<CollectTileMaps, Transform, TileMapRenderer>(ref tileMapQuery);
	}


	private SpriteMaterial ResolveSprite(
		TextureAtlas? textureAtlas,
		string spriteName,
		Guid entityId
	)
	{
		if (textureAtlas is null)
		{
			throw new InvalidOperationException(
				$"SpriteRenderer on entity '{entityId}' has no TextureAtlas"
			);
		}

		var textureAsset =
			textureAtlas.Texture
			?? throw new InvalidOperationException(
				$"TextureAtlas '{textureAtlas.Id}' has no Texture"
			);
		var texture = textures.Get(textureAsset);

		var bounds = FindSpriteBounds(textureAtlas, spriteName);
		var textureRect = new Vector4(
			bounds.X / (float)texture.Width,
			bounds.Y / (float)texture.Height,
			bounds.Z / (float)texture.Width,
			bounds.W / (float)texture.Height
		);

		return new SpriteMaterial(texture, textureRect);
	}


	private static IntVector4 FindSpriteBounds(TextureAtlas textureAtlas, string spriteName)
	{
		foreach (var sprite in textureAtlas.Sprites)
		{
			if (sprite.Name == spriteName) return sprite.Bounds;
		}

		throw new InvalidOperationException(
			$"'{spriteName}' is not in TextureAtlas {textureAtlas.Id}"
		);
	}


	private ITexture2D ResolveTileMapTexture(
		TileMapRenderer renderer,
		Guid entityId
	)
	{
		var distinctTextures = new List<Texture?>();
		var duplicatePositions = new HashSet<IntVector2>();
		var duplicates = new List<IntVector2>();

		foreach (var tile in renderer.Tiles)
		{
			if (!distinctTextures.Contains(tile.Texture))
			{
				distinctTextures.Add(tile.Texture);
			}

			if (!duplicatePositions.Add(tile.GridPosition))
			{
				duplicates.Add(tile.GridPosition);
			}
		}

		if (distinctTextures.Count > 1)
		{
			var texturesString = string.Join(
				", ",
				distinctTextures.Select(x => x?.Id)
			);
			throw new NotSupportedException(
				$"Multiple textures in tilemap: {texturesString}"
			);
		}

		var texture = distinctTextures.FirstOrDefault();
		if (texture is null)
		{
			throw new NotSupportedException("No textures in tilemap");
		}

		if (duplicates.Count != 0)
		{
			throw new InvalidOperationException(
				$"TileMapRenderer on entity '{entityId}' has duplicate tile positions: " +
				string.Join(", ", duplicates)
			);
		}

		return textures.Get(texture);
	}


	private int GetLayer(Guid entityId) =>
		ecs.GetOptionalComponent<RenderLayer>(entityId).Layer;


	private static Vector4 ToColor(Color32 color) =>
		new(
			color.R / 255f,
			color.G / 255f,
			color.B / 255f,
			color.A / 255f
		);



	private readonly record struct SpriteMaterial(
		ITexture2D Texture,
		Vector4 TextureRect
	);



	private sealed class CollectSprites(
		SceneRenderPass pass,
		IRenderFrame frame,
		Frustum frustum
	) : IQuery<Transform, SpriteRenderer>
	{
		public void Execute(
			Span<Guid> entityIds,
			Span<Transform> transforms,
			Span<SpriteRenderer> renderers
		)
		{
			Span<Vector3> worldCorners = stackalloc Vector3[4];

			for (var i = 0; i < entityIds.Length; i++)
			{
				var entityId = entityIds[i];
				ref readonly var renderer = ref renderers[i];
				var material = pass.ResolveSprite(
					renderer.TextureAtlas,
					renderer.SpriteName,
					entityId
				);

				var matrix = transforms[i].WorldMatrix;

				for (var cornerIndex = 0; cornerIndex < worldCorners.Length; cornerIndex++)
				{
					worldCorners[cornerIndex] =
						Vector3.Transform(LocalCorners[cornerIndex], matrix);
				}

				if (!frustum.Intersects(worldCorners)) continue;

				var worldCenter = Vector3.Transform(
					new Vector3(
						0.5f - renderer.Pivot.X,
						0.5f - renderer.Pivot.Y,
						0f
					),
					matrix
				);
				var depth = Vector3.Transform(worldCenter, frame.CameraView).Z;

				frame.Draw(new SpriteDraw
				{
					Texture = material.Texture,
					Transform = matrix,
					Pivot = renderer.Pivot,
					Color = ToColor(renderer.Color),
					TextureRect = material.TextureRect,
					Layer = pass.GetLayer(entityId),
					Depth = depth,
				});
			}
		}
	}



	private sealed class CollectTileMaps(
		SceneRenderPass pass,
		IRenderFrame frame
	) : IQuery<Transform, TileMapRenderer>
	{
		public void Execute(
			Span<Guid> entityIds,
			Span<Transform> transforms,
			Span<TileMapRenderer> renderers
		)
		{
			for (var i = 0; i < entityIds.Length; i++)
			{
				var entityId = entityIds[i];
				var renderer = renderers[i];
				var texture = pass.ResolveTileMapTexture(renderer, entityId);

				var tiles = new TileMapTile[renderer.Tiles.Count];
				for (var tileIndex = 0; tileIndex < renderer.Tiles.Count; tileIndex++)
				{
					var tile = renderer.Tiles[tileIndex];
					tiles[tileIndex] = new TileMapTile
					{
						GridPosition = new Vector2(
							tile.GridPosition.X,
							tile.GridPosition.Y
						),
						UvPosition = new Vector2(
							tile.UvPosition.X,
							tile.UvPosition.Y
						),
					};
				}

				var matrix = transforms[i].WorldMatrix;
				var size = renderer.RectangleSize;
				var localCenter = new Vector3(size.X * 0.5f, size.Y * 0.5f, 0f);
				var worldCenter = Vector3.Transform(localCenter, matrix);
				var depth = Vector3.Transform(worldCenter, frame.CameraView).Z;

				frame.Draw(new TileMapDraw
				{
					Texture = texture,
					Tiles = tiles,
					Transform = matrix,
					RectangleSize = new Vector2(size.X, size.Y),
					Layer = pass.GetLayer(entityId),
					Depth = depth,
				});
			}
		}
	}
}
