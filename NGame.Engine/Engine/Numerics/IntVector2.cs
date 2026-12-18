using System.Globalization;
using System.Numerics;

namespace NGame.Engine;



/// <summary>
/// A vector with two 32-bit integer components.
/// Use it for whole-number vectors, for example tile or pixel coordinates.
/// </summary>
public readonly struct IntVector2 : IEquatable<IntVector2>
{
	/// <summary>The horizontal component.</summary>
	public readonly int X;

	/// <summary>The vertical component.</summary>
	public readonly int Y;


	/// <summary>A vector with all components set to zero.</summary>
	public static readonly IntVector2 Zero = new(0);

	/// <summary>A vector with all components set to one.</summary>
	public static readonly IntVector2 One = new(1);

	/// <summary>The unit vector pointing along the X axis.</summary>
	public static readonly IntVector2 UnitX = new(1, 0);

	/// <summary>The unit vector pointing along the Y axis.</summary>
	public static readonly IntVector2 UnitY = new(0, 1);


	/// <summary>
	/// Creates a vector with both components set to <paramref name="value"/>.
	/// </summary>
	public IntVector2(int value) : this(value, value)
	{
	}

	/// <summary>
	/// Creates a vector from its components.
	/// </summary>
	public IntVector2(int x, int y)
	{
		X = x;
		Y = y;
	}


	/// <summary>
	/// The squared length of the vector.
	/// Compare squared distances to avoid a square root.
	/// </summary>
	public int LengthSquared() => (X * X) + (Y * Y);


	/// <summary>
	/// Deconstructs the vector into its components.
	/// </summary>
	public void Deconstruct(out int x, out int y)
	{
		x = X;
		y = Y;
	}


	public static IntVector2 operator +(IntVector2 left, IntVector2 right) =>
		new(left.X + right.X, left.Y + right.Y);

	public static IntVector2 operator -(IntVector2 left, IntVector2 right) =>
		new(left.X - right.X, left.Y - right.Y);

	public static IntVector2 operator -(IntVector2 value) => new(-value.X, -value.Y);

	public static IntVector2 operator *(IntVector2 left, IntVector2 right) =>
		new(left.X * right.X, left.Y * right.Y);

	public static IntVector2 operator *(IntVector2 value, int scalar) =>
		new(value.X * scalar, value.Y * scalar);

	public static IntVector2 operator *(int scalar, IntVector2 value) => value * scalar;

	public static IntVector2 operator /(IntVector2 left, IntVector2 right) =>
		new(left.X / right.X, left.Y / right.Y);

	public static IntVector2 operator /(IntVector2 value, int scalar) =>
		new(value.X / scalar, value.Y / scalar);

	public static bool operator ==(IntVector2 left, IntVector2 right) =>
		left.Equals(right);

	public static bool operator !=(IntVector2 left, IntVector2 right) =>
		!left.Equals(right);


	/// <summary>
	/// Converts to a floating-point vector.
	/// </summary>
	public static implicit operator Vector2(IntVector2 value) => new(value.X, value.Y);

	/// <summary>
	/// Converts from a floating-point vector by truncating each component.
	/// </summary>
	public static explicit operator IntVector2(Vector2 value) =>
		new((int)value.X, (int)value.Y);

	/// <summary>
	/// Widens to a 3-dimensional vector by setting the Z component to zero.
	/// </summary>
	public static implicit operator IntVector3(IntVector2 value) => new(value, 0);

	/// <summary>
	/// Widens to a 4-dimensional vector by setting the Z and W components to zero.
	/// </summary>
	public static implicit operator IntVector4(IntVector2 value) => new(value, 0, 0);


	public bool Equals(IntVector2 other) => (X == other.X) && (Y == other.Y);

	public override bool Equals(object? obj) => obj is IntVector2 other && Equals(other);

	public override int GetHashCode() => HashCode.Combine(X, Y);

	public override string ToString() =>
		string.Format(CultureInfo.InvariantCulture, "{{X:{0} Y:{1}}}", X, Y);
}
