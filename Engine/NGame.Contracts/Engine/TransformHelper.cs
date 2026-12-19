using System.Numerics;

namespace NGame.Engine;



/// <summary>
/// How the fields of a <see cref="Transform"/> compose into a matrix. Tools that
/// place entities without running the engine use this, so what they show matches
/// what the engine renders.
/// </summary>
public static class TransformHelper
{
	public static float NormalizeDegreesToRadians(float input)
	{
		while (input < 0f) input += 360f;
		input %= 360f;
		return float.DegreesToRadians(input);
	}


	public static Matrix4x4 GenerateMatrix(
		Vector3 position,
		Vector3 eulerAngles,
		Vector3 scale
	)
	{
		var translation = Matrix4x4.CreateTranslation(position);

		var rotation =
			Quaternion.CreateFromYawPitchRoll(
				NormalizeDegreesToRadians(eulerAngles.Y),
				NormalizeDegreesToRadians(eulerAngles.X),
				NormalizeDegreesToRadians(-eulerAngles.Z)
			);

		var rotationMatrix = Matrix4x4.CreateFromQuaternion(rotation);
		var scaled = Matrix4x4.CreateScale(scale);
		return scaled * rotationMatrix * translation;
	}
}
