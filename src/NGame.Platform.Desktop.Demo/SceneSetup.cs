using System.Drawing;
using System.Numerics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Platform.Desktop.Demo.Gui;

namespace NGame.Platform.Desktop.Demo;



public static class SceneSetup
{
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



public class TestEntityAdder(IEcs ecs)
{
	public void AddTestEntities()
	{
		ecs
			.AddEntity("Camera", Guid.NewGuid())
			.WithComponents([
				new Transform { Position = new Vector3(0, 0, -8) },
				new Camera
				{
					OrthographicSize = 20,
					ViewType = ViewType.Orthographic
				},
				new CameraMover()
			]);


		ecs
			.AddEntity("Background", Guid.NewGuid())
			.WithComponents([
				new Transform
				{
					Position = new Vector3(0, 0, -5.0f),
					Scale = new Vector3(10, 10, 1)
				},
				new SpriteRenderer
				{
					Texture = new Texture
					{
						Id = Guid.Parse("77480204-8a15-4911-a499-619eab91f05b"),
						Size = new Size(512, 512)
					},
					SpriteRectangle = new Rectangle(0, 0, 512, 512)
				}
			]);


		AddSprite(
			"Top",
			new Vector3(0, 2, 0),
			Guid.Parse("10d3ee37-2432-473b-a537-8081bf08fbbc"),
			new Size(128, 128)
		);

		AddSprite(
			"Right",
			new Vector3(2, 0, 0),
			Guid.Parse("d3ac74d1-ceaf-4347-bf5b-72a6699eb244"),
			new Size(128, 128)
		);

		AddSprite(
			"Bottom",
			new Vector3(0, -2, 0),
			Guid.Parse("b911d958-5d44-42ad-89aa-b5383c4458e2"),
			new Size(128, 128)
		);

		AddSprite(
			"Left",
			new Vector3(-2, 0, 0),
			Guid.Parse("25e14d34-f26c-496f-b234-7d8e17a01a19"),
			new Size(128, 128)
		);


		ecs
			.AddEntity("colour sheet 1")
			.WithComponents([
				new Transform
				{
					Position = new Vector3(-3, 1, 0),
					Scale = new Vector3(3, 3, 1)
				},
				new SpriteRenderer
				{
					Texture = new Texture
					{
						Id = Guid.Parse("7eff9524-d478-407a-bff7-7c87551963f1"),
						Size = new Size(128, 128)
					},
					SpriteRectangle = new Rectangle(0, 0, 128, 128)
				}
			]);

		ecs
			.AddEntity("colour sheet 2")
			.WithComponents([
				new Transform { Position = new Vector3(-3, 2, 0) },
				new SpriteRenderer
				{
					Texture = new Texture
					{
						Id = Guid.Parse("7eff9524-d478-407a-bff7-7c87551963f1"),
						Size = new Size(128, 128)
					},
					SpriteRectangle = new Rectangle(0, 0, 128, 128)
				}
			]);

		ecs
			.AddEntity("colour sheet 3")
			.WithComponents([
				new Transform
				{
					Position = new Vector3(-2, 1, 0),
					EulerAngles = new Vector3(0, 0, 45)
				},
				new SpriteRenderer
				{
					Texture = new Texture
					{
						Id = Guid.Parse("7eff9524-d478-407a-bff7-7c87551963f1"),
						Size = new Size(128, 128)
					},
					SpriteRectangle = new Rectangle(0, 0, 128, 128)
				}
			]);

		ecs
			.AddEntity("TheGui")
			.WithComponents([
				new GuiRenderer
				{
					GuiDefinition = new GameGui
					{
						Id = Guid.Parse("6103f620-0ef5-4a7c-b0bb-a2087ab55b19")
					}
				}
			]);

		ecs
			.AddEntity("A Piece of Text")
			.WithComponents([
				new FontRenderer
				{
					Font = new Font
					{
						Id = Guid.Parse("2e0b178a-03b2-4f9c-8c20-09ebbc9134e7")
					},
					Size = 54
				}
			]);
	}


	private void AddSprite(
		string name,
		Vector3 position,
		Guid textureId,
		Size textureSize
	)
	{
		ecs
			.AddEntity(name)
			.WithComponents([
				new Transform
				{
					Position = position
				},
				new SpriteRenderer
				{
					Texture = new Texture
					{
						Id = textureId,
						Size = textureSize
					},
					SpriteRectangle = new Rectangle(Point.Empty, textureSize)
				}
			]);
	}
}
