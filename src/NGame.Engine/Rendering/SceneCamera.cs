using System.Numerics;
using NGame.Ecs;
using NGame.Engine;

namespace NGame.Rendering;



/// <summary>
/// Tracks the scene camera component and computes its render matrices for the
/// current viewport.
/// </summary>
public sealed class SceneCamera(IEcs ecs) : IComponentChangeListener<Camera>
{
	private Guid? _cameraEntityId;
	private Camera? _camera;
	private Vector2 _viewportSize = Vector2.One;

	public bool HasCamera => _cameraEntityId != null;


	public void Add(Guid entityId, Camera component)
	{
		if (_cameraEntityId != null)
		{
			throw new InvalidOperationException("More than one camera");
		}

		_cameraEntityId = entityId;
		_camera = component;
	}


	public void Remove(Guid entityId, Camera component)
	{
		if (_cameraEntityId != entityId) return;

		_cameraEntityId = null;
		_camera = null;
	}


	public void SetViewportSize(Vector2 viewportSize)
	{
		if (viewportSize.X <= 0f || viewportSize.Y <= 0f)
		{
			throw new ArgumentOutOfRangeException(
				nameof(viewportSize),
				"Viewport size must be positive."
			);
		}

		_viewportSize = viewportSize;
	}


	public CameraRenderState? Update()
	{
		if (_cameraEntityId is not { } cameraEntityId) return null;

		var camera = ecs.GetOptionalComponent<Camera>(cameraEntityId) ?? _camera;
		if (camera is null) return null;

		var transform = ecs.GetComponent<Transform>(cameraEntityId);
		var projection =
			camera.ViewType switch
			{
				ViewType.Perspective =>
					CameraMath.CreatePerspectiveProjection(
						camera.OrthographicSize,
						_viewportSize
					),
				ViewType.Orthographic =>
					CameraMath.CreateOrthographicProjection(
						camera.OrthographicSize,
						_viewportSize
					),
				_ => throw new ArgumentOutOfRangeException(
					nameof(camera.ViewType),
					camera.ViewType,
					null
				),
			};

		var view = CameraMath.CreateView(transform.WorldMatrix);
		return new CameraRenderState(view, view * projection);
	}
}
