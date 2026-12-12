using System.Globalization;
using System.Numerics;
using System.Text.Json.Serialization;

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
	private bool _localMatrixIsDirty = true;
	internal bool ParentChanged;

	internal readonly bool TransformChanged => _localMatrixIsDirty || ParentChanged;


	/// <summary>
	/// The translation relative to the parent transformation.
	/// </summary>
	public Vector3 Position
	{
		readonly get => _position;
		set => SetLocalTransformValue(ref _position, value);
	}

	/// <summary>
	/// The rotation relative to the parent transformation in Euler angles.
	/// </summary>
	public Vector3 EulerAngles
	{
		readonly get => _eulerAngles;
		set => SetLocalTransformValue(ref _eulerAngles, value);
	}

	/// <summary>
	/// The scaling relative to the parent transformation.
	/// </summary>
	public Vector3 Scale
	{
		readonly get => _scale;
		set => SetLocalTransformValue(ref _scale, value);
	}

	/// <summary>
	/// The parent entity. Null means this transform is a root.
	/// </summary>
	public Entity? Parent
	{
		get;
		set
		{
			if (EqualityComparer<Entity?>.Default.Equals(field, value)) return;

			field = value;
			ParentChanged = true;
		}
	}

	/// <summary>
	/// The local transformation matrix, relative to the parent.
	/// </summary>
	[JsonIgnore]
	public Matrix4x4 LocalMatrix
	{
		get
		{
			if (!_localMatrixIsDirty) return field;

			_localMatrixIsDirty = false;
			return field = TransformHelper.GenerateMatrix(
				_position,
				_eulerAngles,
				_scale
			);
		}
	}

	/// <summary>
	/// The world transformation matrix, computed by the transform hierarchy system.
	/// </summary>
	[JsonIgnore]
	public Matrix4x4 WorldMatrix { get; set; } = Matrix4x4.Identity;


	public override readonly string ToString() =>
		string.Format(
			CultureInfo.InvariantCulture,
			"Position: {0} Rotation: {1} Scale: {2}",
			_position,
			_eulerAngles,
			_scale
		);


	private void SetLocalTransformValue<TValue>(ref TValue field, TValue value)
	{
		if (EqualityComparer<TValue>.Default.Equals(field, value)) return;

		field = value;
		_localMatrixIsDirty = true;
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
