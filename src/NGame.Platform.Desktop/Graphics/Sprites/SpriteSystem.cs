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


	public void Add(Guid entityId, SpriteRenderer component) =>
		_materials[entityId] = ResolveMaterial(entityId, component);


	public void Remove(Guid entityId, SpriteRenderer component) =>
		_materials.Remove(entityId);


	public void Draw()
	{
		spriteSorter.PrepareFrame();

		var query = new CollectSprites(this, spriteSorter);
		query.SetFrameData(
			globalDataBuffer.CameraView,
			globalDataBuffer.CameraFrustum
		);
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


	private SpriteMaterial ResolveMaterial(Guid entityId, SpriteRenderer component)
	{
		var textureAtlas =
			component.TextureAtlas
			?? throw new InvalidOperationException(
				$"SpriteRenderer on entity '{entityId}' has no TextureAtlas"
			);

		var atlasId = textureAtlas.Id;

		if (!atlasBuffer.AtlasIsLoaded(atlasId)) atlasBuffer.LoadAtlas(textureAtlas);

		var textureId = atlasBuffer.GetTextureId(textureAtlas);
		var rectangleId = atlasBuffer.GetRectangleId(atlasId, component.SpriteName);

		return new SpriteMaterial
		{
			TextureId = textureId,
			RectangleId = rectangleId,
			Offset = component.Offset,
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
		private static readonly Vector3[] LocalCorners =
			[new(0f, 0f, 0f), new(1f, 0f, 0f), new(0f, 1f, 0f), new(1f, 1f, 0f)];

		private Matrix4x4 _view;
		private Frustum _frustum;


		public void SetFrameData(Matrix4x4 view, Frustum frustum)
		{
			_view = view;
			_frustum = frustum;
		}


		public void Execute(
			Span<Guid> entityIds,
			Span<Transform> transforms,
			Span<SpriteRenderer> renderers
		)
		{
			Span<Vector3> worldCorners = stackalloc Vector3[4];

			for (var i = 0; i < entityIds.Length; i++)
			{
				ref readonly var renderer = ref renderers[i];

				if (!system._materials.TryGetValue(entityIds[i], out var material))
				{
					material = system.ResolveMaterial(entityIds[i], renderer);
					system._materials[entityIds[i]] = material;
				}

				var matrix = transforms[i].WorldMatrix;

				for (var cornerIndex = 0; cornerIndex < worldCorners.Length; cornerIndex++)
				{
					worldCorners[cornerIndex] =
						Vector3.Transform(LocalCorners[cornerIndex], matrix);
				}

				if (!_frustum.Intersects(worldCorners)) continue;

				var localCenter = new Vector3(
					0.5f - material.Offset.X,
					0.5f - material.Offset.Y,
					0f
				);
				var worldCenter = Vector3.Transform(localCenter, matrix);
				var depth = Vector3.Transform(worldCenter, _view).Z;

				spriteSorter.Add(renderer, material, matrix, depth);
			}
		}
	}
}
