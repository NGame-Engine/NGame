using System.Numerics;
using Demo.Core.Gui;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Plugin.Font;
using NGame.Plugin.ImGui.NET;
using NGame.Plugin.MyraUI;
using NGame.Prefabs;
using NGame.Rendering;
using ImGuiApi = ImGuiNET.ImGui;

namespace Demo.Core;



public static class SceneSetup
{
	public static IHostApplicationBuilder AddDemoCore(
		this IHostApplicationBuilder builder
	) =>
		builder
			.AddNGame()
			.AddMyraUI()
			.AddFontPlugin()
			.AddImGuiNET()
			.AddTestEntities();


	public static IHost UseDemoCore(this IHost host) =>
		host
			.UseNGame()
			.UseMyraUI()
			.UseFontPlugin()
			.UseImGuiNET()
			.UseNGameTypesInThisAssembly(typeof(SceneSetup).Assembly)
			.UseTestEntities();


	public static IHostApplicationBuilder AddTestEntities(
		this IHostApplicationBuilder app
	)
	{
		app.Services.AddTransient<TestEntityAdder>();

		return app;
	}


	public static IHost UseTestEntities(this IHost host)
	{
		var testEntityAdder = host.Services.GetRequiredService<TestEntityAdder>();
		testEntityAdder.AddTestEntities();

		return host;
	}
}



public class TestEntityAdder(
	IPrefabLoader prefabLoader,
	IEcs ecs,
	ImGuiUI imguiUi
)
{
	public void AddTestEntities()
	{
		prefabLoader.LoadStartSceneFromConfiguration();

		imguiUi.Draw += () =>
		{
			ImGuiApi.SetNextWindowPos(new Vector2(260, 20));
			ImGuiApi.SetNextWindowSize(new Vector2(260, 110));
			ImGuiApi.Begin("ImGui.NET Demo");
			ImGuiApi.Text("Hello from ImGui plugin!");
			ImGuiApi.Button("Click me");
			ImGuiApi.End();
		};

		AddSprite(
			"Right",
			new Vector3(2, 0, 0),
			Guid.Parse("d3ac74d1-ceaf-4347-bf5b-72a6699eb244"),
			new IntVector2(128, 128),
			new Color32(220, 20, 60, 255)
		);

		AddSprite(
			"Bottom",
			new Vector3(0, -2, 0),
			Guid.Parse("b911d958-5d44-42ad-89aa-b5383c4458e2"),
			new IntVector2(128, 128)
		);

		AddSprite(
			"Left",
			new Vector3(-2, 0, 0),
			Guid.Parse("25e14d34-f26c-496f-b234-7d8e17a01a19"),
			new IntVector2(128, 128)
		);

		ecs
			.AddEntity("TheGui")
			.WithComponents([
				new Transform(),
				new RenderLayer
				{
					Layer = 100,
				},
				new GuiRenderer
				{
					GuiDefinition = new GuiDefinition
					{
						Id = Guid.Parse("6103f620-0ef5-4a7c-b0bb-a2087ab55b19"),
					},
				},
				new MyGui(),
			]);

		ecs
			.AddEntity("A Piece of Text")
			.WithComponents([
				new Transform
				{
					Position = new Vector3(20, 20, 0),
				},
				new RenderLayer
				{
					Layer = 100,
				},
				new FontRenderer
				{
					Font = new Font
					{
						Id = Guid.Parse("2e0b178a-03b2-4f9c-8c20-09ebbc9134e7"),
					},
					Size = 54,
					Text = "Hello from Font plugin!",
					Color = new Color32(220, 20, 60, 255),
				},
			]);

		ecs
			.AddEntity("TheImGui")
			.WithComponents([
				new Transform(),
				new RenderLayer
				{
					Layer = 101,
				},
				new ImGuiRenderer(),
			]);

		ecs
			.AddEntity("World Text")
			.WithComponents([
				new Transform
				{
					Position = new Vector3(2, 2, 0),
					Scale = new Vector3(0.02f, 0.02f, 1),
				},
				new RenderLayer
				{
					Layer = 1,
				},
				new FontRenderer
				{
					Font = new Font
					{
						Id = Guid.Parse("2e0b178a-03b2-4f9c-8c20-09ebbc9134e7"),
					},
					Size = 54,
					Text = "World text",
					Color = Color32.White,
					Space = RenderSpace.World,
				},
			]);
	}


	private void AddSprite(
		string name,
		Vector3 position,
		Guid textureId,
		IntVector2 textureSize,
		Color32? color = null
	)
	{
		ecs
			.AddEntity(name)
			.WithComponents([
				new Transform
				{
					Position = position,
				},
				new SpriteRenderer
				{
					TextureAtlas = new TextureAtlas
					{
						Id = Guid.NewGuid(),
						Texture = new Texture
						{
							Id = textureId,
						},
						Sprites =
						[
							new Sprite("all",
								new IntVector4(IntVector2.Zero, textureSize))
						],
					},
					SpriteName = "all",
					Color = color ?? Color32.White,
				},
			]);
	}
}
