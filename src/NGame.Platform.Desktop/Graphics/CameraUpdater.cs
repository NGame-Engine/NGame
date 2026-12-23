using System.Numerics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NGame.Ecs;
using NGame.Engine;
using Silk.NET.Maths;

namespace NGame.Platform.Desktop.Graphics;



internal class CameraUpdater(
	ILogger<CameraUpdater> logger,
	IOptions<WindowSettings> windowOptions,
	IEcs ecs,
	GlobalDataBuffer globalDataBuffer
)
	: IComponentChangeListener<Camera>
{
	/// <summary>
	/// Allows us to use positive X = right, positive Y = up and positive Z = forward
	/// </summary>
	private static readonly Matrix4x4 ZFlipMatrix =
		Matrix4x4.CreateScale(1f, 1f, -1f);

	private Guid? CameraEntityId { get; set; }
	private Camera? Camera { get; set; }
	private Matrix4x4 Projection { get; set; }


	public void Add(Guid entityId, Camera component)
	{
		if (Camera != null)
		{
			throw new InvalidOperationException("More than one camera");
		}

		CameraEntityId = entityId;
		Camera = component;

		var windowSettings = windowOptions.Value;
		var screenSize = windowSettings.StartSize;
		SetScreenSize(screenSize);
	}


	public void SetScreenSize(Vector2D<int> newSize)
	{
		var aspectRatio = (float)newSize.Y / newSize.X;
		var size = Camera!.OrthographicSize;

		Projection =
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
				_ => throw new IndexOutOfRangeException(nameof(Camera.ViewType)),
			};
	}


	public void Remove(Guid entityId, Camera component)
	{
		CameraEntityId = null;
		Camera = null;
	}


	public void Update()
	{
		if (CameraEntityId is not { } cameraEntityId)
		{
			logger.LogWarning("No Camera in scene");
			return;
		}

		var transform = ecs.GetComponent<Transform>(cameraEntityId);
		var cameraWorld = transform.WorldMatrix;
		Matrix4x4.Invert(cameraWorld, out var viewMatrix);

		var viewProjection = viewMatrix * Projection;
		var frustum = Frustum.FromViewProjection(viewProjection);

		globalDataBuffer.UpdateData(viewMatrix, viewProjection, frustum);
	}
}
