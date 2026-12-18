using System.Drawing;
using Microsoft.Extensions.Logging;
using NGameEditor.Backend.InterProcessCommunication;
using NGameEditor.Bridge.InterProcessCommunication;
using NGameEditor.Bridge.Results;
using NGameEditor.Bridge.Scenes;
using Silk.NET.Windowing;

namespace NGameEditor.Backend.Scenes;



public interface ISceneRenderer
{
	Result SetUpSceneRendering(string memoryFilePath, Size frameSize);


	Result RenderSceneToSharedMemory(CameraData cameraData);
}



public class SceneRenderer(
	IWindow view,
	//GL gl,
	IRenderThreadDispatcher renderThreadDispatcher,
	IClientRunner<IFrontendApi> clientRunner,
	//CameraSystem cameraSystem,
	ILogger<SceneRenderer> logger
) : ISceneRenderer, IDisposable
{
	private MemoryFileWrapper? _memoryFileWrapper;


	private bool _hasBeenCalled;


	public Result SetUpSceneRendering(string memoryFilePath, Size frameSize)
	{
		if (_hasBeenCalled) throw new InvalidOperationException("hasBeenCalled");
		_hasBeenCalled = true;

		//view.Size = new Vector2D<int>(frameSize.Width, frameSize.Height);

		var memoryFileSize = frameSize.Width * frameSize.Height * 3;
		_memoryFileWrapper = new MemoryFileWrapper(memoryFilePath, memoryFileSize);

		return Result.Success();
	}


	public unsafe Result RenderSceneToSharedMemory(CameraData cameraData)
	{
		renderThreadDispatcher.Dispatch(() =>
			{
				try
				{
					/*
					var cameraEntity = cameraSystem.Camera;
					if (cameraEntity == null)
					{
						throw new NotSupportedException("Camera null");
					}

					var direction = new Vector2(cameraData.X, cameraData.Y);
					var position = new Vector3(direction.X, direction.Y, 0);
					cameraEntity.WorldMatrix *= Matrix4x4.CreateTranslation(position);
					*/


					/*using (var fileLock = _memoryFileWrapper!.Lock())
					{
						gl.ReadPixels(
							0,
							0,
							(uint)view.Size.X,
							(uint)view.Size.Y,
							PixelFormat.Rgb,
							PixelType.UnsignedByte,
							fileLock.Address.ToPointer()
						);
					}*/

					clientRunner
						.GetClientService()
						.Then(x => x.NotifySceneViewRendered())
						.IfError(logger.Log);
				}
				catch (Exception e)
				{
					Console.WriteLine(e);
					throw;
				}
			}
		);


		return Result.Success();
	}


	public void Dispose()
	{
		_memoryFileWrapper?.Dispose();
	}
}
