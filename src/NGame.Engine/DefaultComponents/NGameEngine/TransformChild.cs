using System.Numerics;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



[Component(Discriminator = "NGame.Engine.TransformChild")]
public struct TransformChild()
{
	private bool _hasChanged = true;


	/// <summary>
	/// The translation relative to the parent transformation.
	/// </summary>
	public Vector3 Position
	{
		get;
		set => SetLocalTransformValue(out field, value);
	}

	/// <summary>
	/// The rotation relative to the parent transformation in Euler angles.
	/// </summary>
	public Vector3 EulerAngles
	{
		get;
		set => SetLocalTransformValue(out field, value);
	}

	/// <summary>
	/// The scaling relative to the parent transformation.
	/// </summary>
	public Vector3 Scale
	{
		get;
		set => SetLocalTransformValue(out field, value);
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
	}

	public required Entity Parent { get; set; }


	private void SetLocalTransformValue<TValue>(out TValue field, TValue value)
	{
		field = value;
		_hasChanged = true;
	}
}
