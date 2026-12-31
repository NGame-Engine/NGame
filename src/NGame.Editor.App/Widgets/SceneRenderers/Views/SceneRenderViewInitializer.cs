using System.Numerics;
using System.Reactive.Linq;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.Core.Preview;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneRenderers.Views;



public class SceneRenderViewInitializer(
	SceneRenderViewModel sceneRenderViewModel,
	SceneState sceneState,
	ISolutionSessionProvider sessionProvider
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
		sessionProvider.CurrentChanged
			.ObserveOn(UiThreadScheduler.Capture())
			.Subscribe(_ => Refresh());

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
