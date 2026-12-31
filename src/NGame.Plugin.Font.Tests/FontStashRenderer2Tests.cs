using System.Numerics;
using AwesomeAssertions;
using FontStashSharp;
using FontStashSharp.Interfaces;
using NGame.Plugin.Font;
using NGame.Rendering;
using NSubstitute;

namespace NGame.Plugin.Font.Tests;



public class FontStashRenderer2Tests
{
	[Fact]
	public void DrawQuad_SubmitsTrianglesWithContext()
	{
		var renderer = new FontStashRenderer2(Substitute.For<ITexture2DManager>());
		var frame = new RecordingFrame { ViewportSize = new Vector2(800, 600) };
		var texture = new FakeTexture(32, 32);
		var transform = Matrix4x4.CreateTranslation(10, 20, 0);

		renderer.BeginFrame(frame);
		renderer.SetContext(4, 2f, RenderSpace.World, transform);
		renderer.Begin();
		var tl = Vertex(0, 0, 0, 0);
		var tr = Vertex(10, 0, 1, 0);
		var bl = Vertex(0, 10, 0, 1);
		var br = Vertex(10, 10, 1, 1);
		renderer.DrawQuad(texture, ref tl, ref tr, ref bl, ref br);
		renderer.End();
		renderer.EndFrame();

		frame.Draws.Should().ContainSingle();
		var draw = frame.Draws[0];
		draw.Texture.Should().BeSameAs(texture);
		draw.Layer.Should().Be(4);
		draw.Depth.Should().Be(2f);
		draw.Space.Should().Be(RenderSpace.World);
		draw.Transform.Should().Be(transform);
		draw.Vertices.Length.Should().Be(4);
		draw.Indices.ToArray().Should().Equal(0u, 1u, 2u, 2u, 1u, 3u);
		draw.Vertices.Span[1].TextureCoordinate.Should().Be(new Vector2(1, 0));
	}


	[Fact]
	public void TextureChange_SplitsBatch()
	{
		var renderer = new FontStashRenderer2(Substitute.For<ITexture2DManager>());
		var frame = new RecordingFrame();
		var first = new FakeTexture(32, 32);
		var second = new FakeTexture(32, 32);

		renderer.BeginFrame(frame);
		renderer.SetContext(0, 0f, RenderSpace.Screen, Matrix4x4.Identity);
		renderer.Begin();
		var tl = Vertex(0, 0, 0, 0);
		var tr = Vertex(10, 0, 1, 0);
		var bl = Vertex(0, 10, 0, 1);
		var br = Vertex(10, 10, 1, 1);
		renderer.DrawQuad(first, ref tl, ref tr, ref bl, ref br);
		renderer.DrawQuad(second, ref tl, ref tr, ref bl, ref br);
		renderer.End();
		renderer.EndFrame();

		frame.Draws.Should().HaveCount(2);
		frame.Draws[0].Texture.Should().BeSameAs(first);
		frame.Draws[1].Texture.Should().BeSameAs(second);
	}


	[Fact]
	public void Dispose_ClearsBufferedVertices()
	{
		var renderer = new FontStashRenderer2(Substitute.For<ITexture2DManager>());
		var frame = new RecordingFrame();
		renderer.BeginFrame(frame);
		renderer.SetContext(0, 0f, RenderSpace.Screen, Matrix4x4.Identity);
		renderer.Begin();
		var tl = Vertex(0, 0, 0, 0);
		var tr = Vertex(10, 0, 1, 0);
		var bl = Vertex(0, 10, 0, 1);
		var br = Vertex(10, 10, 1, 1);
		renderer.DrawQuad(new FakeTexture(4, 4), ref tl, ref tr, ref bl, ref br);

		renderer.Dispose();
		renderer.End();
		renderer.EndFrame();

		frame.Draws.Should().BeEmpty();
	}


	private static VertexPositionColorTexture Vertex(float x, float y, float u, float v) =>
			new()
			{
				Position = new Vector3(x, y, 0),
				Color = FSColor.White,
				TextureCoordinate = new Vector2(u, v),
			};



	private sealed class RecordingFrame : IRenderFrame
	{
		public Vector2 ViewportSize { get; init; } = new(800, 600);
		public Matrix4x4 CameraView { get; init; } = Matrix4x4.Identity;
		public List<TriangleDraw> Draws { get; } = [];


		public void Draw(in TriangleDraw draw) => Draws.Add(draw);
	}



	private sealed class FakeTexture(int width, int height) : ITexture2D
	{
		public int Width { get; } = width;
		public int Height { get; } = height;
		public TextureFormat Format => TextureFormat.Rgba8;


		public void Dispose() { }
	}
}
