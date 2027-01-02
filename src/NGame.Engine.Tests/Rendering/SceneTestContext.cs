using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.DefaultComponents;
using NGame.Ecs;
using NGame.Ecs.ChangeBuffers;

namespace NGame.Engine.Tests.Rendering;



internal sealed class SceneTestContext : IDisposable
{
	private readonly IHost _app;


	private SceneTestContext(IHost app)
	{
		_app = app;
	}


	public IEcs Ecs => _app.Services.GetRequiredService<IEcs>();


	public static SceneTestContext Create()
	{
		var builder = Host.CreateApplicationBuilder();
		builder.AddNGame();
		var app = builder.Build();
		app.UseNGame();

		return new SceneTestContext(app);
	}


	public Guid AddEntity(params object[] components)
	{
		var entityId = Ecs.AddEntity("Entity")
			.WithComponents(components)
			.EntityId;
		ApplyChanges();
		return entityId;
	}


	public void ApplyChanges() =>
		_app.Services.GetRequiredService<FrameChangeApplier>().Update();


	public void UpdateTransforms()
	{
		ApplyChanges();
		_app.Services.GetRequiredService<TransformSystem>().Update();
	}


	public void Dispose() => _app.Dispose();
}
