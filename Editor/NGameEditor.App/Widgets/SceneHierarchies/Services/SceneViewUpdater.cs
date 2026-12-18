using System.IO;
using NGameEditor.Bridge;
using NGameEditor.Bridge.InterProcessCommunication;
using NGameEditor.Bridge.Results;
using NGameEditor.Bridge.Scenes;
using Size = System.Drawing.Size;

namespace NGameEditor.App.Widgets.SceneHierarchies.Services;



public interface ISceneViewUpdater
{
	Size FrameBufferSize { get; }
	MemoryFileWrapper MemoryFileWrapper { get; }

	Result SetUpSceneView();
	Result UpdateSceneView();
}



public class SceneViewUpdater : ISceneViewUpdater
{
	private readonly IClientRunner<IBackendApi> _clientRunner;
	private readonly string _memoryFilePath;


	public SceneViewUpdater(IClientRunner<IBackendApi> clientRunner)
	{
		_clientRunner = clientRunner;

		_memoryFilePath = Path.GetFullPath("MyMemoryFile.bin");
		FrameBufferSize = new Size(800, 600);
		var memoryFileSize = FrameBufferSize.Width * FrameBufferSize.Height * 3;
		MemoryFileWrapper = new MemoryFileWrapper(_memoryFilePath, memoryFileSize);
	}


	public Size FrameBufferSize { get; }
	public MemoryFileWrapper MemoryFileWrapper { get; }


	public Result SetUpSceneView() =>
		_clientRunner
			.GetClientService()
			.Then(x => x.SetUpSceneRendering(_memoryFilePath, FrameBufferSize));


	public Result UpdateSceneView() =>
		_clientRunner
			.GetClientService()
			.Then(x => x.RenderSceneToSharedMemory(new CameraData(0f, 0f)));
}
