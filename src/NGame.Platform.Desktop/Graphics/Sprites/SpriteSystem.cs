using System.Numerics;
using NGame.Ecs;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.Sprites;



internal class SpriteSystem(
	GlobalDataBuffer globalDataBuffer,
	IEcs ecs,
	LowLevelCalls lowLevelCalls,
	uint vertexArray,
	GlVertexBuffer vertexBuffer,
	AtlasBuffer atlasBuffer,
	SpriteSorter spriteSorter,
	uint program
) : IComponentChangeListener<SpriteRenderer>
{
	private readonly Dictionary<Guid, SpriteMaterial> _materials = [];


	public void Add(Entity entity, SpriteRenderer component) =>
		_materials[entity.Id] = ResolveMaterial(entity, component);


	public void Remove(Entity entity, SpriteRenderer component) =>
		_materials.Remove(entity.Id);


	public void Draw()
	{
		spriteSorter.PrepareFrame();

		var query = new CollectSprites(this, spriteSorter);
		query.SetFrameData(globalDataBuffer.CameraAabb);
		ecs.Execute<CollectSprites, Transform, SpriteRenderer>(ref query);

		if (spriteSorter.VisibleCount == 0) return;

		if (spriteSorter.CapacityHasChanged)
		{
			vertexBuffer.SetBufferData(new GpuSprite[spriteSorter.Capacity]);
		}


		var sortResult = spriteSorter.Sort();

		atlasBuffer.BindBufferBase();
		
		vertexBuffer.UpdateData(sortResult.Sprites);

		lowLevelCalls.EnableDefaultBlending();
		lowLevelCalls.BindVertexArray(vertexArray);
		lowLevelCalls.UseProgram(program);

		foreach (var batch in sortResult.Batches)
		{
			DrawSprites(batch.TextureId, batch.StartIndex, batch.Count);
		}
	}


	private SpriteMaterial ResolveMaterial(Entity entity, SpriteRenderer component)
	{
		var textureAtlas =
			component.TextureAtlas
			?? throw new InvalidOperationException(
				$"SpriteRenderer on entity '{entity.Name}' has no TextureAtlas"
			);

		var atlasId = textureAtlas.Id;

		if (!atlasBuffer.AtlasIsLoaded(atlasId)) atlasBuffer.LoadAtlas(textureAtlas);

		var textureId = atlasBuffer.GetTextureId(textureAtlas);
		var rectangleId = atlasBuffer.GetRectangleId(atlasId, component.SpriteName);

		return new SpriteMaterial
		{
			TextureId = textureId,
			RectangleId = rectangleId,
			Offset = component.Offset
		};
	}


	private static ScreenRectangle GetWorldBounds(in Matrix4x4 m, Vector2 offset)
	{
		var cx = 0.5f - offset.X;
		var cy = 0.5f - offset.Y;

		var centerX = cx * m.M11 + cy * m.M21 + m.M41;
		var centerY = cx * m.M12 + cy * m.M22 + m.M42;

		var halfX = 0.5f * (MathF.Abs(m.M11) + MathF.Abs(m.M21));
		var halfY = 0.5f * (MathF.Abs(m.M12) + MathF.Abs(m.M22));

		return new ScreenRectangle
		{
			Left = centerX - halfX,
			Right = centerX + halfX,
			Bottom = centerY - halfY,
			Top = centerY + halfY
		};
	}


	private void DrawSprites(uint textureId, int startIndex, int spriteSetLength)
	{
		lowLevelCalls.BindTexture(textureId);
		vertexBuffer.BindVertexBuffer(startIndex);

		lowLevelCalls.DrawTrianglesInstanced(0, 4u, (uint)spriteSetLength);
	}


	public void Destroy()
	{
		vertexBuffer.Delete();
		lowLevelCalls.DeleteVertexArray(vertexArray);
		lowLevelCalls.DeleteProgram(program);
		atlasBuffer.Delete();
	}



	private sealed class CollectSprites(
		SpriteSystem system,
		SpriteSorter spriteSorter
	) : IQuery<Transform, SpriteRenderer>
	{
		private ScreenRectangle _cameraAabb;


		public void SetFrameData(ScreenRectangle cameraAabb)
		{
			_cameraAabb = cameraAabb;
		}


		public void Execute(
			Span<Entity> entities,
			Span<Transform> transforms,
			Span<SpriteRenderer> renderers
		)
		{
			for (var i = 0; i < entities.Length; i++)
			{
				ref readonly var renderer = ref renderers[i];

				if (!system._materials.TryGetValue(entities[i].Id, out var material))
				{
					material = system.ResolveMaterial(entities[i], renderer);
					system._materials[entities[i].Id] = material;
				}

				var matrix = transforms[i].WorldMatrix;

				var worldBounds = GetWorldBounds(matrix, material.Offset);
				if (!_cameraAabb.Overlaps(worldBounds)) continue;

				spriteSorter.Add(renderer, material, matrix);
			}
		}
	}
}
