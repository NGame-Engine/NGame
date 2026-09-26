using System.Drawing;
using System.Numerics;
using NGame.Ecs;
using NGame.Engine;
using NGame.UpdateLoop;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Sprites;



internal class SpriteSystem(
	IEcs ecs,
	GL gl,
	uint vertexArray,
	uint vertexBuffer,
	uint indicesLength,
	uint elementBuffer,
	uint instancesBuffer,
	uint program,
	int startIndexLocation,
	TextureRegistry textureRegistry
) : IPipeline, IComponentChangeListener<SpriteRenderer>, IUpdateable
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
	}


	public void Render()
	{
		gl.Enable(EnableCap.Blend);
		gl.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

		gl.BindVertexArray(vertexArray);
		gl.UseProgram(program);


		gl.BindBuffer(BufferTargetARB.ShaderStorageBuffer, instancesBuffer);

		gl.BufferData(
			BufferTargetARB.ShaderStorageBuffer,
			(ReadOnlySpan<SpriteBufferObject>)_spriteBufferObjects.ToArray(),
			BufferUsageARB.DynamicDraw
		);

		gl.BindBufferBase(BufferTargetARB.ShaderStorageBuffer, 1, instancesBuffer);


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


	private unsafe void DrawSprites(uint textureId, int startIndex, int spriteSetLength)
	{
		gl.ActiveTexture(TextureUnit.Texture0);
		gl.BindTexture(TextureTarget.Texture2D, textureId);

		gl.Uniform1(startIndexLocation, startIndex);

		gl.DrawElementsInstanced(
			PrimitiveType.Triangles,
			indicesLength,
			DrawElementsType.UnsignedInt,
			(void*)0,
			(uint)spriteSetLength
		);
	}


	public void Destroy()
	{
		gl.DeleteBuffer(instancesBuffer);
		gl.DeleteBuffer(vertexBuffer);
		gl.DeleteBuffer(elementBuffer);
		gl.DeleteVertexArray(vertexArray);
		gl.DeleteProgram(program);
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
