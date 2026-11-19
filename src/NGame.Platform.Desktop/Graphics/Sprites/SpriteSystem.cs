using System.Drawing;
using System.Numerics;
using NGame.Ecs;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.Sprites;



internal class SpriteSystem(
	IEcs ecs,
	TextureAssetLoader textureAssetLoader,
	IGraphicsApi graphicsApi
) : ISystem<SpriteRenderer>
{
	private readonly List<SpriteBufferObject> _spriteBufferObjects = [];


	public void Add(Entity entity, SpriteRenderer component)
	{
		var samplerKey = textureAssetLoader.Get(component.Texture!);

		var spriteBufferObject = new SpriteBufferObject
		{
			Transform = Matrix4x4.Identity,
			Color = component.Color.ToVector4(),
			TextureId = samplerKey.Handle,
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

		graphicsApi.DrawSprites(
			_spriteBufferObjects
				.Select(x=>
					new GpuSprite
					{
						Transform = x.Transform,
						Color = x.Color,
						SpriteRectangle = x.SpriteRectangle,
						TextureId = x.TextureId,
						Offset = x.Offset
					}
				)
				.ToArray()
			);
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
