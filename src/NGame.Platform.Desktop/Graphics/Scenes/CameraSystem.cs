using System.Numerics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NGame.Engine;
using Silk.NET.Maths;
using Silk.NET.OpenGL;

namespace NGame.Platform.Desktop.Graphics.Scenes;



internal class CameraSystem(
	ILogger<CameraSystem> logger,
	IOptions<WindowSettings> windowOptions,
	IEcs ecs,
	GL gl,
	GlobalDataBuffer globalDataBuffer
)
	: ISystem<Camera>
{
	/// <summary>
	/// Allows us to use positive X = right, positive Y = up and positive Z = forward
	/// </summary>
	private static readonly Matrix4x4 ZFlipMatrix =
		Matrix4x4.CreateScale(1f, 1f, -1f);

	private Entity? CameraEntity { get; set; }
	private Camera? Camera { get; set; }
	private Matrix4x4 PerspectiveMatrix { get; set; }


	public void Add(Entity entity, Camera component)
	{
		if (Camera != null)
		{
			throw new InvalidOperationException("More than one camera");
		}

		CameraEntity = entity;
		Camera = component;

		var windowSettings = windowOptions.Value;
		var screenSize = windowSettings.StartSize;
		SetScreenSize(screenSize);
	}


	public void SetScreenSize(Vector2D<int> newSize)
	{
		var aspectRatio = (float)newSize.Y / newSize.X;
		var size = Camera!.OrthographicSize;

		PerspectiveMatrix =
			Camera.ViewType switch
			{
				ViewType.Perspective =>
					ZFlipMatrix *
					Matrix4x4.CreatePerspective(
						size / 20,
						size * aspectRatio / 20,
						0.1f,
						200.0f
					)
					* ZFlipMatrix,
				ViewType.Orthographic =>
					Matrix4x4.CreateOrthographic(
						size,
						size * aspectRatio,
						0.1f,
						200.0f
					) * ZFlipMatrix,
				_ => throw new IndexOutOfRangeException(nameof(Camera.ViewType))
			};
	}


	public void Remove(Entity entity, Camera component)
	{
		CameraEntity = null;
		Camera = null;
	}


	public void Update()
	{
		if (CameraEntity == null)
		{
			logger.LogWarning("No Camera in scene");
			return;
		}

		var transform = ecs.GetComponent<Transform>(CameraEntity);
		var transformMatrix = transform.Matrix;
		Matrix4x4.Invert(transformMatrix, out var viewMatrix);
		var cameraMatrix = viewMatrix * PerspectiveMatrix;
		var sceneBufferObject = new SceneBufferObject { cameraTransform = cameraMatrix };

		globalDataBuffer.BindBufferBase(gl);
		globalDataBuffer.UpdateData(gl, sceneBufferObject);
	}
}
