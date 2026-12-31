using System.Numerics;
using AwesomeAssertions;
using NGame.Ecs;
using NGame.Engine;
using NGame.Plugin.ImGui.NET;
using NGame.Rendering;
using NSubstitute;
using ImGuiApi = ImGuiNET.ImGui;

namespace NGame.Plugin.ImGui.NET.Tests;



public class ImGuiRendererSystemTests
{
	[Fact]
	public void Collect_SubmitsDrawDataFromCallbacks()
	{
		var entityId = Guid.NewGuid();
		var ecs = Substitute.For<IEcs>();
		ecs.HasComponent<Transform>(entityId).Returns(false);
		ecs.GetOptionalComponent<RenderLayer>(entityId)
				.Returns(new RenderLayer { Layer = 6 });
		var input = CreateInput();
		var textureFactory = new FakeTextureFactory();
		var ui = new ImGuiUI();
		ui.Draw += () =>
		{
			ImGuiApi.SetNextWindowPos(new Vector2(10, 10));
			ImGuiApi.SetNextWindowSize(new Vector2(200, 100));
			ImGuiApi.Begin("Test");
			ImGuiApi.Text("Hello");
			ImGuiApi.End();
		};

		using var system = new ImGuiRendererSystem(
				ecs,
				input,
				textureFactory,
				ui
		);
		system.Add(entityId, new ImGuiRenderer());
		var frame = new RecordingFrame { ViewportSize = new Vector2(800, 600) };

		system.Collect(frame);

		frame.Draws.Should().NotBeEmpty();
		frame.Draws.Should().OnlyContain(draw =>
				draw.Space == RenderSpace.Screen &&
				draw.Layer == 6 &&
				draw.Depth == 0f);
		frame.Draws.Should().OnlyContain(draw =>
				draw.Vertices.Length > 0 &&
				draw.Indices.Length > 0 &&
				draw.Texture != null);
		frame.Draws[0].Scissor.Should().NotBeNull();
		frame.Draws[0].Scissor!.Value.Width.Should().BeGreaterThan(0);
		frame.Draws[0].Scissor!.Value.Height.Should().BeGreaterThan(0);
	}


	[Fact]
	public void Collect_WorldSpace_UsesCameraDepthAndFlipsLocalY()
	{
		var entityId = Guid.NewGuid();
		var worldMatrix = Matrix4x4.CreateTranslation(1, 2, 3);
		var ecs = Substitute.For<IEcs>();
		ecs.HasComponent<Transform>(entityId).Returns(true);
		ecs.GetOptionalComponent<Transform>(entityId)
				.Returns(new Transform { WorldMatrix = worldMatrix });
		ecs.GetOptionalComponent<RenderLayer>(entityId)
				.Returns(new RenderLayer { Layer = 3 });
		var input = CreateInput();
		var ui = new ImGuiUI();
		ui.Draw += () =>
		{
			ImGuiApi.SetNextWindowPos(new Vector2(10, 10));
			ImGuiApi.SetNextWindowSize(new Vector2(200, 100));
			ImGuiApi.Begin("World");
			ImGuiApi.Text("Hello");
			ImGuiApi.End();
		};

		using var system = new ImGuiRendererSystem(
				ecs,
				input,
				new FakeTextureFactory(),
				ui
		);
		system.Add(entityId, new ImGuiRenderer { Space = RenderSpace.World });
		var frame = new RecordingFrame
		{
			ViewportSize = new Vector2(800, 600),
			CameraView = Matrix4x4.CreateTranslation(0, 0, -5),
		};

		system.Collect(frame);

		frame.Draws.Should().NotBeEmpty();
		frame.Draws.Should().OnlyContain(draw =>
				draw.Space == RenderSpace.World &&
				draw.Layer == 3 &&
				draw.Depth == -2f &&
				draw.Transform == Matrix4x4.CreateScale(1, -1, 1) * worldMatrix);
	}


	private static IInput CreateInput()
	{
		var input = Substitute.For<IInput>();
		input.Devices.Returns([]);
		input.Pointers.Returns([]);
		input.IsDown(Arg.Any<Guid>(), Arg.Any<InputId>()).Returns(false);
		input.GetAxis(Arg.Any<Guid>(), Arg.Any<InputId>()).Returns(0f);
		return input;
	}



	private sealed class RecordingFrame : IRenderFrame
	{
		public Vector2 ViewportSize { get; init; } = new(800, 600);
		public Matrix4x4 CameraView { get; init; } = Matrix4x4.Identity;
		public List<TriangleDraw> Draws { get; } = [];


		public void Draw(in TriangleDraw draw) => Draws.Add(draw);
	}



	private sealed class FakeTextureFactory : ITextureFactory
	{
		public ITexture2D CreateTexture(
				int width,
				int height,
				TextureFormat format,
				ReadOnlySpan<byte> pixels,
				SamplerFilter minFilter,
				SamplerFilter magFilter,
				WrapMode wrapModeU,
				WrapMode wrapModeV,
				bool generateMipmaps
		) =>
				new FakeTexture(width, height);


		public void UpdateTexture(
				ITexture2D texture,
				int x,
				int y,
				int width,
				int height,
				ReadOnlySpan<byte> pixels
		)
		{ }
	}



	private sealed class FakeTexture(int width, int height) : ITexture2D
	{
		public int Width { get; } = width;
		public int Height { get; } = height;
		public TextureFormat Format => TextureFormat.Rgba8;
		public bool Disposed { get; private set; }


		public void Dispose() => Disposed = true;
	}
}
