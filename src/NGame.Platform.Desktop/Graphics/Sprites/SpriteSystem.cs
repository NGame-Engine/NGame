using System.Drawing;
using System.Numerics;
using NGame.Ecs;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.Sprites;



internal class SpriteSystem(
	IEcs ecs,
	IGraphicsApi graphicsApi,
	uint vertexArray,
	uint vertexBuffer,
	uint indicesLength,
	uint elementBuffer,
	uint instancesBuffer,
	uint program,
	int startIndexLocation,
	TextureRegistry textureRegistry
) : ISystem<SpriteRenderer>
{
	private readonly List<SpriteBufferObject> _spriteBufferObjects = [];


	public void Add(Entity entity, SpriteRenderer component)
	{
		var samplerKey = textureRegistry.Get(component.Texture!);

		var spriteBufferObject = new SpriteBufferObject
		{
			Transform = Matrix4x4.Identity,
			Color = component.Color.ToVector4(),
			TextureId = samplerKey.TextureId,
			SpriteRectangle =
				ToRelativeVector4(component.SpriteRectangle, samplerKey.Size),
			Offset = component.Offset
		};

		_spriteBufferObjects.Add(spriteBufferObject);
	}


	private static Vector4 ToRelativeVector4(Rectangle rectangle, Size size) =>
		new()
		{
			X = (float)rectangle.X / size.Width,
			Y = (float)rectangle.Y / size.Height,
			Z = (float)rectangle.Width / size.Width,
			W = (float)rectangle.Height / size.Height
		};


	public void Remove(Entity entity, SpriteRenderer component)
	{
		_spriteBufferObjects.RemoveAt(_spriteBufferObjects.Count - 1);
	}


	public void Update()
	{
		var query = new UpdateIntermediateList(_spriteBufferObjects);
		ecs.Execute<UpdateIntermediateList, Transform, SpriteRenderer>(ref query);

		graphicsApi.EnableBlend();

		graphicsApi.BindVertexArray(vertexArray);
		graphicsApi.UseProgram(program);

		graphicsApi.SetBufferData(
			BufferTarget.Storage, instancesBuffer, [.. _spriteBufferObjects]);

		graphicsApi.UseBuffer(BufferTarget.Storage, instancesBuffer, 1);


		if (_spriteBufferObjects.Count == 0) return;


		var startIndex = 0;
		var spriteSetLength = 1;
		var textureId = _spriteBufferObjects[0].TextureId;
		for (var index = 1; index < _spriteBufferObjects.Count; index++)
		{
			var loopTextureId = _spriteBufferObjects[index].TextureId;

			if (loopTextureId == textureId)
			{
				spriteSetLength++;
				continue;
			}

			DrawSprites(textureId, startIndex, spriteSetLength);
			startIndex = index;
			spriteSetLength = 1;
			textureId = loopTextureId;
		}

		DrawSprites(textureId, startIndex, spriteSetLength);
	}


	private void DrawSprites(uint textureId, int startIndex, int spriteSetLength)
	{
		graphicsApi.BindTexture(textureId);
		graphicsApi.Uniform(startIndexLocation, startIndex);
		graphicsApi.DrawTrianglesInstanced(indicesLength, (uint)spriteSetLength);
	}


	public void Destroy()
	{
		graphicsApi.DeleteBuffer(instancesBuffer);
		graphicsApi.DeleteBuffer(vertexBuffer);
		graphicsApi.DeleteBuffer(elementBuffer);
		graphicsApi.DeleteVertexArray(vertexArray);
		graphicsApi.DeleteProgram(program);
	}



	private class UpdateIntermediateList(
		List<SpriteBufferObject> spriteBufferObjects
	)
		: IQuery<Transform, SpriteRenderer>
	{
		private int _counter;


		public void Execute(
			Span<Entity> entities,
			Span<Transform> component1Span,
			Span<SpriteRenderer> component2Span
		)
		{
			for (var i = 0; i < entities.Length; i++)
			{
				var spriteBufferObject = spriteBufferObjects[_counter];

				spriteBufferObject.Transform = component1Span[i].Matrix;

				var spriteRenderer = component2Span[i];
				spriteBufferObject.Color = spriteRenderer.Color.ToVector4();
				//var samplerKey = textureRegistry.Get(spriteRenderer.Texture!);
				//spriteBufferObject.TextureIndex = samplerKey.Index;
				//spriteBufferObject.SpriteRectangle = spriteRenderer.SpriteRectangle
				//.ToRelativeVector4(samplerKey.Size);
				//spriteBufferObject.Offset = spriteRenderer.Offset;

				spriteBufferObjects[_counter] = spriteBufferObject;

				_counter++;
			}
		}
	}
}
