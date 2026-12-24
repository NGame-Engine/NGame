using System.Drawing;
using System.Numerics;
using AwesomeAssertions;
using FontStashSharp;
using FontStashSharp.Interfaces;
using Myra.Graphics2D;
using NGame.Engine;
using NGame.Plugin.MyraUI;
using NGame.Rendering;
using NSubstitute;

namespace NGame.Plugin.MyraUI.Tests;



public class MyraRendererTests
{
	[Fact]
	public void DrawQuad_SubmitsTrianglesWithContext()
	{
		var textureManager = Substitute.For<ITexture2DManager>();
		var renderer = new MyraRenderer(textureManager);
		var frame = new RecordingFrame { ViewportSize = new Vector2(800, 600) };
		var texture = new FakeTexture(8, 8);
		var transform = Matrix4x4.CreateTranslation(10, 20, 0);

		renderer.BeginFrame(frame);
		renderer.SetContext(7, 3f, RenderSpace.World, transform);
		renderer.Begin(TextureFiltering.Linear);
		renderer.Scissor = new Rectangle(5, 6, 100, 50);
		var tl = topLeft;
		var tr = topRight;
		var bl = bottomLeft;
		var br = bottomRight;
		renderer.DrawQuad(texture, ref tl, ref tr, ref bl, ref br);
		renderer.End();
		renderer.EndFrame();

		frame.Draws.Should().ContainSingle();
		var draw = frame.Draws[0];
		draw.Texture.Should().BeSameAs(texture);
		draw.Layer.Should().Be(7);
		draw.Depth.Should().Be(3f);
		draw.Space.Should().Be(RenderSpace.World);
		draw.Transform.Should().Be(transform);
		draw.Scissor.Should().Be(new ScissorRect(5, 6, 100, 50));
		draw.Vertices.Length.Should().Be(4);
		draw.Indices.ToArray().Should().Equal(0u, 1u, 2u, 2u, 1u, 3u);
		draw.Vertices.Span[0].Color.Should().Be(
				new Vector4(1f, 128 / 255f, 64 / 255f, 1f)
		);
		draw.Vertices.Span[0].TextureCoordinate.Should().Be(new Vector2(0f, 0f));
	}


	[Fact]
	public void TextureAndScissorChanges_SplitBatches()
	{
		var renderer = new MyraRenderer(Substitute.For<ITexture2DManager>());
		var frame = new RecordingFrame { ViewportSize = new Vector2(800, 600) };
		var first = new FakeTexture(8, 8);
		var second = new FakeTexture(8, 8);

		renderer.BeginFrame(frame);
		renderer.SetContext(0, 0f, RenderSpace.Screen, Matrix4x4.Identity);
		renderer.Begin(TextureFiltering.Linear);
		var tl = topLeft;
		var tr = topRight;
		var bl = bottomLeft;
		var br = bottomRight;
		renderer.DrawQuad(first, ref tl, ref tr, ref bl, ref br);
		renderer.DrawQuad(second, ref tl, ref tr, ref bl, ref br);
		renderer.Scissor = new Rectangle(1, 2, 3, 4);
		renderer.DrawQuad(second, ref tl, ref tr, ref bl, ref br);
		renderer.End();
		renderer.EndFrame();

		frame.Draws.Should().HaveCount(3);
		frame.Draws.Select(draw => draw.Indices.Length).Should().Equal(6, 6, 6);
		frame.Draws[0].Texture.Should().BeSameAs(first);
		frame.Draws[1].Scissor.Should().Be(new ScissorRect(0, 0, 800, 600));
		frame.Draws[2].Scissor.Should().Be(new ScissorRect(1, 2, 3, 4));
	}


	[Fact]
	public void CameraView_GetDepthReturnsViewSpaceZ()
	{
		IRenderFrame frame = new RecordingFrame
		{
			CameraView = Matrix4x4.CreateTranslation(0, 0, -5),
		};

		frame.GetDepth(new Vector3(0, 0, 3)).Should().Be(-2f);
	}


	[Fact]
	public void SetMouseCursorType_RequestsEngineCursor()
	{
		var input = Substitute.For<IInput>();
		input.Devices.Returns([]);
		input.Pointers.Returns([]);
		var platform = new MyraPlatform(
				input,
				new MyraRenderer(Substitute.For<ITexture2DManager>())
		);

		platform.SetMouseCursorType(Myra.Graphics2D.UI.MouseCursorType.Hand);

		input.Received(1).SetCursor(CursorStyle.Hand);
	}


	private static readonly VertexPositionColorTexture topLeft = new()
	{
		Position = new Vector3(0, 0, 0),
		Color = new FSColor(255, 128, 64, 255),
		TextureCoordinate = new Vector2(0, 0),
	};
	private static readonly VertexPositionColorTexture topRight = new()
	{
		Position = new Vector3(10, 0, 0),
		Color = FSColor.White,
		TextureCoordinate = new Vector2(1, 0),
	};
	private static readonly VertexPositionColorTexture bottomLeft = new()
	{
		Position = new Vector3(0, 10, 0),
		Color = FSColor.White,
		TextureCoordinate = new Vector2(0, 1),
	};
	private static readonly VertexPositionColorTexture bottomRight = new()
	{
		Position = new Vector3(10, 10, 0),
		Color = FSColor.White,
		TextureCoordinate = new Vector2(1, 1),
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
