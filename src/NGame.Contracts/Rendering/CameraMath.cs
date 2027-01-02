using System.Numerics;

namespace NGame.Rendering;



/// <summary>
/// Shared camera projection math used by game and editor renderers.
/// </summary>
public static class CameraMath
{
	/// <summary>
	/// Allows positive X to point right, positive Y up and positive Z forward.
	/// </summary>
	private static readonly Matrix4x4 ZFlipMatrix = Matrix4x4.CreateScale(1f, 1f, -1f);


	/// <summary>
	/// Creates the perspective projection for an orthographic size and viewport.
	/// </summary>
	public static Matrix4x4 CreatePerspectiveProjection(
		float orthographicSize,
		Vector2 viewportSize
	)
	{
		ValidateArguments(orthographicSize, viewportSize);

		var aspectRatio = viewportSize.Y / viewportSize.X;
		return
			ZFlipMatrix *
			Matrix4x4.CreatePerspective(
				orthographicSize / 20f,
				orthographicSize * aspectRatio / 20f,
				0.1f,
				200f
			) *
			ZFlipMatrix;
	}


	/// <summary>
	/// Creates the orthographic projection for an orthographic size and viewport.
	/// </summary>
	public static Matrix4x4 CreateOrthographicProjection(
		float orthographicSize,
		Vector2 viewportSize
	)
	{
		ValidateArguments(orthographicSize, viewportSize);

		var aspectRatio = viewportSize.Y / viewportSize.X;
		return
			Matrix4x4.CreateOrthographic(
				orthographicSize,
				orthographicSize * aspectRatio,
				0.1f,
				200f
			) *
			ZFlipMatrix;
	}


	/// <summary>
	/// Returns the view matrix for a camera world transform.
	/// </summary>
	public static Matrix4x4 CreateView(Matrix4x4 cameraWorld)
	{
		if (!Matrix4x4.Invert(cameraWorld, out var view))
		{
			throw new InvalidOperationException(
				"Camera transform cannot be inverted."
			);
		}

		return view;
	}


	private static void ValidateArguments(
		float orthographicSize,
		Vector2 viewportSize
	)
	{
		if (orthographicSize <= 0f)
		{
			throw new ArgumentOutOfRangeException(
				nameof(orthographicSize),
				"Orthographic size must be positive."
			);
		}

		if (viewportSize.X <= 0f || viewportSize.Y <= 0f)
		{
			throw new ArgumentOutOfRangeException(
				nameof(viewportSize),
				"Viewport size must be positive."
			);
		}
	}
}
