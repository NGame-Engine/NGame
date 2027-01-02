using System.Numerics;
using AwesomeAssertions;
using NGame.Rendering;

namespace NGame.Engine.Tests.Rendering;



public class SceneCameraTests
{
	[Fact]
	public void Update_ComputesViewAndProjectionForCurrentViewport()
	{
		using var context = SceneTestContext.Create();
		var component = new Camera
		{
			OrthographicSize = 10,
			ViewType = ViewType.Orthographic,
		};
		var entityId = context.AddEntity(
			new Transform { Position = new Vector3(1f, 2f, 3f) },
			component
		);
		context.UpdateTransforms();
		var camera = new SceneCamera(context.Ecs);
		camera.SetViewportSize(new Vector2(800, 600));
		camera.Add(entityId, component);

		var state = camera.Update();

		state.Should().NotBeNull();
		var view = CameraMath.CreateView(
			Matrix4x4.CreateTranslation(1f, 2f, 3f)
		);
		var viewport = new Vector2(800, 600);
		var projection = CameraMath.CreateOrthographicProjection(10f, viewport);
		state!.Value.View.Should().Be(view);
		state!.Value.ViewProjection.Should().Be(view * projection);
	}


	[Fact]
	public void Add_ThrowsForSecondCamera()
	{
		using var context = SceneTestContext.Create();
		var camera = new SceneCamera(context.Ecs);
		var firstId = context.AddEntity(
			new Transform(),
			new Camera()
		);

		camera.Add(firstId, new Camera());

		var act = () => camera.Add(Guid.NewGuid(), new Camera());
		act.Should().Throw<InvalidOperationException>();
	}


	[Fact]
	public void Remove_ClearsTrackedCamera()
	{
		using var context = SceneTestContext.Create();
		var camera = new SceneCamera(context.Ecs);
		var component = new Camera();
		var entityId = context.AddEntity(new Transform(), component);
		camera.Add(entityId, component);

		camera.Remove(entityId, component);

		camera.Update().Should().BeNull();
	}
}
