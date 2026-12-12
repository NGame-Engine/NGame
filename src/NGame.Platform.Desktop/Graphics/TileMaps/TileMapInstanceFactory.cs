using System.Numerics;
using System.Runtime.InteropServices;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.TileMaps;



internal class TileMapInstanceFactory(
	GL gl,
	LowLevelCalls lowLevelCalls,
	ShaderApi shaderApi,
	TextureAssetLoader textureAssetLoader
)
{
	public TileMapInstance Create(TileMapRenderer tileMapRenderer, in Transform transform)
	{
		var textures =
			tileMapRenderer
				.Tiles
				.Select(x => x.Texture)
				.Distinct()
				.ToList();


		if (textures.Count > 1)
		{
			var texturesString = textures.Aggregate("", (a, b) => $"{a}, {b?.Id}");
			throw new NotSupportedException(
				$"Multiple textures in tilemap: {texturesString}"
			);
		}

		var texture =
			textures.FirstOrDefault() ??
			throw new NotSupportedException("No textures in tilemap");

		var textureKey = textureAssetLoader.Get(texture);


		var duplicatePositions =
			tileMapRenderer
				.Tiles
				.GroupBy(x => x.GridPosition)
				.Where(x => x.Count() > 1)
				.Select(x => x.Key)
				.ToList();

		if (duplicatePositions.Count != 0)
		{
			throw new InvalidOperationException(
				$"Duplicate tile positions: {string.Join(", ", duplicatePositions)}"
			);
		}


		var textureSize = textureKey.Size.ToVector2();
		var rectangleSize = tileMapRenderer.RectangleSize.ToVector2();

		var gpuTileMap = new GpuTileMap
		{
			Transform = transform.WorldMatrix,
			UvSize = rectangleSize / textureSize,
			HalfTexel = new Vector2(0.5f) / textureSize
		};
		
		var tileMapBuffer = GlBuffer.Create(
			lowLevelCalls,
			BufferTargetARB.UniformBuffer,
			BufferUsageARB.DynamicDraw,
			[gpuTileMap]
		);


		var gpuTiles =
			tileMapRenderer
				.Tiles
				.Select(x =>
					new GpuTile
					{
						Position = x.GridPosition * Vector2.One,
						UV = x.UvPosition / textureSize,
					}
				)
				.ToArray();


		var vertexArray = lowLevelCalls.GenVertexArray();
		lowLevelCalls.BindVertexArray(vertexArray);


		const uint bindingIndex = 0u;

		var tileBuffer = GlVertexBuffer.Create(
			lowLevelCalls,
			BufferTargetARB.ArrayBuffer,
			BufferUsageARB.StaticDraw,
			gpuTiles,
			bindingIndex
		);

		gl.VertexAttribFormat(
			0u,
			2,
			VertexAttribType.Float,
			false,
			(uint)Marshal.OffsetOf<GpuTile>(nameof(GpuTile.Position))
		);
		gl.VertexAttribBinding(0u, bindingIndex);
		gl.EnableVertexAttribArray(0u);

		gl.VertexAttribFormat(
			1u,
			2,
			VertexAttribType.Float,
			false,
			(uint)Marshal.OffsetOf<GpuTile>(nameof(GpuTile.UV))
		);
		gl.VertexAttribBinding(1u, bindingIndex);
		gl.EnableVertexAttribArray(1u);

		gl.VertexBindingDivisor(bindingIndex, 1);


		var vertexSource = Resources.VertexShader.GetUtf8String();
		var fragmentSource = Resources.FragmentShader.GetUtf8String();
		var program = shaderApi.CompileShader(vertexSource, fragmentSource);


		return new TileMapInstance(
			lowLevelCalls,
			tileMapBuffer,
			textureKey,
			vertexArray,
			tileBuffer,
			program
		);
	}
}
