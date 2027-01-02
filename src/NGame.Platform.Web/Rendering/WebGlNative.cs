using System.Numerics;
using System.Runtime.InteropServices;
using NGame.Rendering;

namespace NGame.Platform.Web.Rendering;



internal static unsafe class WebGlNative
{
	private const string Library = "ngame_webgl";


	[DllImport(Library)]
	internal static extern int ng_webgl_init(
		[MarshalAs(UnmanagedType.LPUTF8Str)] string canvasSelector
	);


	[DllImport(Library)]
	internal static extern void ng_webgl_shutdown();


	[DllImport(Library)]
	internal static extern void ng_webgl_begin_frame(
		int width,
		int height,
		float* cameraViewProjection,
		float red,
		float green,
		float blue,
		float alpha
	);


	[DllImport(Library)]
	internal static extern void ng_webgl_end_frame();


	[DllImport(Library)]
	internal static extern uint ng_webgl_create_texture(
		int width,
		int height,
		byte* rgba,
		int minFilter,
		int magFilter,
		int wrapU,
		int wrapV,
		int generateMipmaps
	);


	[DllImport(Library)]
	internal static extern void ng_webgl_update_texture(
		uint handle,
		int x,
		int y,
		int width,
		int height,
		byte* rgba
	);


	[DllImport(Library)]
	internal static extern void ng_webgl_delete_texture(uint handle);


	[DllImport(Library)]
	internal static extern void ng_webgl_draw_sprites(WebGlSprite* sprites, int count);


	[DllImport(Library)]
	internal static extern void ng_webgl_draw_tilemaps(
		WebGlTileMap* maps,
		int mapCount,
		WebGlTile* tiles,
		int tileCount
	);


	[DllImport(Library)]
	internal static extern void ng_webgl_draw_triangles(
		WebGlTriangleBatch* batches,
		int batchCount,
		RenderVertex* vertices,
		int vertexCount,
		uint* indices,
		int indexCount
	);
}



[StructLayout(LayoutKind.Sequential)]
internal struct WebGlSprite
{
	public Matrix4x4 Transform;
	public Vector4 TextureRect;
	public Vector4 Color;
	public Vector2 Pivot;
	public uint Texture;
	public int ScissorX;
	public int ScissorY;
	public int ScissorWidth;
	public int ScissorHeight;
	public int HasScissor;
}



[StructLayout(LayoutKind.Sequential)]
internal struct WebGlTile
{
	public Vector2 Position;
	public Vector2 Uv;
}



[StructLayout(LayoutKind.Sequential)]
internal struct WebGlTileMap
{
	public uint Texture;
	public Matrix4x4 Transform;
	public Vector2 UvSize;
	public Vector2 HalfTexel;
	public int TileOffset;
	public int TileCount;
	public int ScissorX;
	public int ScissorY;
	public int ScissorWidth;
	public int ScissorHeight;
	public int HasScissor;
}



[StructLayout(LayoutKind.Sequential)]
internal struct WebGlTriangleBatch
{
	public uint Texture;
	public Matrix4x4 Transform;
	public Matrix4x4 Projection;
	public int IndexStart;
	public int IndexCount;
	public int ScissorX;
	public int ScissorY;
	public int ScissorWidth;
	public int ScissorHeight;
	public int HasScissor;
}
