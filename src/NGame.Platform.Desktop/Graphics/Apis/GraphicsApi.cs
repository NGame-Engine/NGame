using System.Drawing;
using NGame.Engine;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Apis;



public record TextureKey(uint Handle, Size Size);



public interface IGraphicsApi
{
	TextureRegistry TextureRegistry { get; }
	QuadApi QuadApi { get; }

	void SetViewPort(Rectangle rectangle);
	void ClearScreen();
	
	void DrawSprites(ReadOnlySpan<GpuSprite> sprites);

	void AddText(Entity entity, byte[]? fontBytes, int size);
	void DrawTexts();
	void RemoveText(Entity entity);

	void Destroy();
}



internal class GraphicsApi(
	GL gl,
	SpriteApi spriteApi,
	TextApi textApi,
	QuadApi quadApi,
	TextureRegistry textureRegistry
) : IGraphicsApi
{
	public TextureRegistry TextureRegistry { get; } = textureRegistry;
	public QuadApi QuadApi { get; } = quadApi;

	public void SetViewPort(Rectangle rectangle) => gl.Viewport(rectangle);
	
	public void ClearScreen() => gl.Clear(ClearBufferMask.ColorBufferBit);

	public void DrawSprites(ReadOnlySpan<GpuSprite> sprites) =>
		spriteApi.DrawSprites(sprites);


	public void AddText(Entity entity, byte[]? fontBytes, int size) =>
		textApi.Add(entity, fontBytes, size);


	public void DrawTexts() => textApi.DrawTexts();
	public void RemoveText(Entity entity) => textApi.Remove(entity);


	public void Destroy()
	{
		spriteApi.Destroy();
		textApi.Destroy();
		QuadApi.Destroy();
		TextureRegistry.UnloadAllTextures();
	}
}
