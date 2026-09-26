using System.Globalization;
using System.Numerics;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



[Component(Discriminator = "NGame.Engine.Transform")]
public struct Transform()
{
	private Vector3 _position;
	private Vector3 _eulerAngles;
	private Vector3 _scale = Vector3.One;
	private bool _hasChanged = true;


	/// <summary>
	/// The translation relative to the parent transformation.
	/// </summary>
	public Vector3 Position
	{
		readonly get => _position;
		set => SetLocalTransformValue(out _position, value);
	}

	/// <summary>
	/// The rotation relative to the parent transformation in Euler angles.
	/// </summary>
	public Vector3 EulerAngles
	{
		readonly get => _eulerAngles;
		set => SetLocalTransformValue(out _eulerAngles, value);
	}

	/// <summary>
	/// The scaling relative to the parent transformation.
	/// </summary>
	public Vector3 Scale
	{
		readonly get => _scale;
		set => SetLocalTransformValue(out _scale, value);
	}


	public Matrix4x4 Matrix
	{
		get
		{
			if (!_hasChanged) return field;

			_hasChanged = false;
			return field = TransformHelper.GenerateMatrix(Position, EulerAngles, Scale);
		}
		set
		{
			field = value;
			_hasChanged = false;
		}
	} = Matrix4x4.Identity;


	public override readonly string ToString() =>
		string.Format(
			CultureInfo.InvariantCulture,
			"Position: {0} Rotation: {1} Scale: {2}",
			_position,
			_eulerAngles,
			_scale
		);


	private void SetLocalTransformValue<TValue>(out TValue field, TValue value)
	{
		field = value;
		_hasChanged = true;
	}
}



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
