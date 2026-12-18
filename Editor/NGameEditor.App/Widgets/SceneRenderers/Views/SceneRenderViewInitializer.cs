using System.Numerics;
using NGameEditor.App.Projects;
using NGameEditor.App.Shared;
using NGameEditor.App.Widgets.SceneHierarchies.State;
using NGameEditor.Core.Preview;
using ReactiveUI;

namespace NGameEditor.App.Widgets.SceneRenderers.Views;



public class SceneRenderViewInitializer(
	SceneRenderViewModel sceneRenderViewModel,
	SceneState sceneState,
	IProjectSessionProvider sessionProvider,
	IUiThreadDispatcher dispatcher
)
{
	public void Initialize()
	{
		sceneRenderViewModel.MoveCamera =
			ReactiveCommand.Create<Vector2>(direction =>
			{
				sceneRenderViewModel.CameraOffset += direction;
				sceneRenderViewModel.UpdateVisuals();
			});

		sceneState.SceneChanged += Refresh;
		sessionProvider.Started += _ => dispatcher.DoOnUiThread(Refresh);
		sessionProvider.Stopped += () => dispatcher.DoOnUiThread(() => sceneRenderViewModel.Preview = null);

		Refresh();
	}


	private void Refresh()
	{
		var document = sceneState.Document;
		var session = sessionProvider.Current;

		if (document == null || session == null)
		{
			sceneRenderViewModel.Preview = null;
			return;
		}

		var builder = new ScenePreviewBuilder(
			session.Assets,
			session.Types,
			session.JsonOptions
		);
		sceneRenderViewModel.Preview = builder.Build(document);
	}
}
