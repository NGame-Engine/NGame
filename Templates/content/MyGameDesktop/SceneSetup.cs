using System.Drawing;
using System.Numerics;
using NGame.Engine;

namespace MyGameDesktop;

public class EntitySetup(IEcs ecs)
{
    public void AddEntities()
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
            .AddEntity("My Sprite")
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
                        Id = Guid.Parse("39f75f38-e536-47f6-9606-73091ff0a592"),
                        Size = new Size(128, 128)
                    },
                    SpriteRectangle = new Rectangle(0, 0, 128, 128)
                }
            ]);
    }
}