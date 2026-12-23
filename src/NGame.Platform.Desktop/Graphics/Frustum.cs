using System.Numerics;

namespace NGame.Platform.Desktop.Graphics;



internal readonly struct Frustum(
	Vector4 left,
	Vector4 right,
	Vector4 bottom,
	Vector4 top,
	Vector4 near,
	Vector4 far
)
{
	public static Frustum FromViewProjection(in Matrix4x4 viewProjection)
	{
		var column1 = new Vector4(
			viewProjection.M11,
			viewProjection.M21,
			viewProjection.M31,
			viewProjection.M41
		);
		var column2 = new Vector4(
			viewProjection.M12,
			viewProjection.M22,
			viewProjection.M32,
			viewProjection.M42
		);
		var column3 = new Vector4(
			viewProjection.M13,
			viewProjection.M23,
			viewProjection.M33,
			viewProjection.M43
		);
		var column4 = new Vector4(
			viewProjection.M14,
			viewProjection.M24,
			viewProjection.M34,
			viewProjection.M44
		);

		return new Frustum(
			column4 + column1,
			column4 - column1,
			column4 + column2,
			column4 - column2,
			column4 + column3,
			column4 - column3
		);
	}


	public bool Intersects(ReadOnlySpan<Vector3> worldPoints) =>
		!AllOutside(left, worldPoints) &&
		!AllOutside(right, worldPoints) &&
		!AllOutside(bottom, worldPoints) &&
		!AllOutside(top, worldPoints) &&
		!AllOutside(near, worldPoints) &&
		!AllOutside(far, worldPoints);


	private static bool AllOutside(
		Vector4 plane,
		ReadOnlySpan<Vector3> worldPoints
	)
	{
		foreach (var point in worldPoints)
		{
			var distance =
				point.X * plane.X +
				point.Y * plane.Y +
				point.Z * plane.Z +
				plane.W;

			if (distance >= 0f) return false;
		}

		return true;
	}
}
