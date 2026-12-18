using System;
using System.Numerics;
using NGameEditor.App.Widgets.SceneHierarchies.Services;
using NGameEditor.Bridge;
using NGameEditor.Bridge.InterProcessCommunication;
using NGameEditor.Bridge.Results;
using NGameEditor.Bridge.Scenes;
using ReactiveUI;

namespace NGameEditor.App.Widgets.SceneRenderers.Views;



public class SceneRenderViewInitializer(
	SceneRenderViewModel sceneRenderViewModel,
	ISceneViewUpdater sceneViewUpdater,
	IClientRunner<IBackendApi> clientRunner
)
{
	public void Initialize()
	{
		sceneRenderViewModel.Size = sceneViewUpdater.FrameBufferSize;
		sceneRenderViewModel.MemoryFileWrapper = sceneViewUpdater.MemoryFileWrapper;
		sceneRenderViewModel.MoveCamera = ReactiveCommand.Create<Vector2>(UpdateCamera);
	}


	private void UpdateCamera(Vector2 direction)
	{
		clientRunner
			.GetClientService()
			.Then(x =>
				x.RenderSceneToSharedMemory(
					new CameraData(-direction.X, direction.Y)
				)
			)
			.IfError(x => Console.WriteLine(string.Join(",", x)));
	}
}
