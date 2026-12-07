using System.Numerics;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Sprites;



internal class AtlasBufferFactory(
	LowLevelCalls lowLevelCalls,
	TextureAssetLoader textureAssetLoader
) : IFactory<AtlasBuffer>
{
	private const int Capacity = 1024;


	public AtlasBuffer Create()
	{
		var glBuffer = GlBuffer.Create(
			lowLevelCalls,
			BufferTargetARB.UniformBuffer,
			BufferUsageARB.DynamicDraw,
			new Vector4[Capacity]
		);


		return new AtlasBuffer(textureAssetLoader, glBuffer, Capacity);
	}
}
