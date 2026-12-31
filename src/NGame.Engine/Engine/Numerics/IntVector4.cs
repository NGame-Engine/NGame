using System.Globalization;
using System.Numerics;

namespace NGame.Engine;



/// <summary>
/// A vector with four 32-bit integer components.
/// Use it for whole-number vectors, for example RGBA colors or texture regions.
/// </summary>
public readonly struct IntVector4 : IEquatable<IntVector4>
{
	/// <summary>The X component.</summary>
	public readonly int X;

	/// <summary>The Y component.</summary>
	public readonly int Y;

	/// <summary>The Z component.</summary>
	public readonly int Z;

	/// <summary>The W component.</summary>
	public readonly int W;


	/// <summary>A vector with all components set to zero.</summary>
	public static readonly IntVector4 Zero = new(0);

	/// <summary>A vector with all components set to one.</summary>
	public static readonly IntVector4 One = new(1);

	/// <summary>The unit vector pointing along the X axis.</summary>
	public static readonly IntVector4 UnitX = new(1, 0, 0, 0);

	/// <summary>The unit vector pointing along the Y axis.</summary>
	public static readonly IntVector4 UnitY = new(0, 1, 0, 0);

	/// <summary>The unit vector pointing along the Z axis.</summary>
	public static readonly IntVector4 UnitZ = new(0, 0, 1, 0);

	/// <summary>The unit vector pointing along the W axis.</summary>
	public static readonly IntVector4 UnitW = new(0, 0, 0, 1);


	/// <summary>
	/// Creates a vector with all components set to <paramref name="value"/>.
	/// </summary>
	public IntVector4(int value)
		: this(value, value, value, value)
	{
	}

	/// <summary>
	/// Creates a vector from its components.
	/// </summary>
	public IntVector4(int x, int y, int z, int w)
	{
		X = x;
		Y = y;
		Z = z;
		W = w;
	}

	/// <summary>
	/// Creates a vector from a 2-dimensional vector and Z and W components.
	/// </summary>
	public IntVector4(IntVector2 value, int z, int w)
	{
		X = value.X;
		Y = value.Y;
		Z = z;
		W = w;
	}

	/// <summary>
	/// Creates a vector from a 3-dimensional vector and a W component.
	/// </summary>
	public IntVector4(IntVector3 value, int w)
	{
		X = value.X;
		Y = value.Y;
		Z = value.Z;
		W = w;
	}

	/// <summary>
	/// Creates a vector from two 2-dimensional vectors.
	/// The first supplies X and Y, the second supplies Z and W.
	/// </summary>
	public IntVector4(IntVector2 xy, IntVector2 zw)
	{
		X = xy.X;
		Y = xy.Y;
		Z = zw.X;
		W = zw.Y;
	}


	/// <summary>
	/// The squared length of the vector.
	/// Compare squared distances to avoid a square root.
	/// </summary>
	public int LengthSquared() => (X * X) + (Y * Y) + (Z * Z) + (W * W);


	/// <summary>
	/// Deconstructs the vector into its components.
	/// </summary>
	public void Deconstruct(out int x, out int y, out int z, out int w)
	{
		x = X;
		y = Y;
		z = Z;
		w = W;
	}


	public static IntVector4 operator +(IntVector4 left, IntVector4 right) =>
		new(
			left.X + right.X,
			left.Y + right.Y,
			left.Z + right.Z,
			left.W + right.W
		);

	public static IntVector4 operator -(IntVector4 left, IntVector4 right) =>
		new(
			left.X - right.X,
			left.Y - right.Y,
			left.Z - right.Z,
			left.W - right.W
		);

	public static IntVector4 operator -(IntVector4 value) =>
		new(-value.X, -value.Y, -value.Z, -value.W);

	public static IntVector4 operator *(IntVector4 left, IntVector4 right) =>
		new(
			left.X * right.X,
			left.Y * right.Y,
			left.Z * right.Z,
			left.W * right.W
		);

	public static IntVector4 operator *(IntVector4 value, int scalar) =>
		new(
			value.X * scalar,
			value.Y * scalar,
			value.Z * scalar,
			value.W * scalar
		);

	public static IntVector4 operator *(int scalar, IntVector4 value) => value * scalar;

	public static IntVector4 operator /(IntVector4 left, IntVector4 right) =>
		new(
			left.X / right.X,
			left.Y / right.Y,
			left.Z / right.Z,
			left.W / right.W
		);

	public static IntVector4 operator /(IntVector4 value, int scalar) =>
		new(
			value.X / scalar,
			value.Y / scalar,
			value.Z / scalar,
			value.W / scalar
		);

	public static bool operator ==(IntVector4 left, IntVector4 right) =>
		left.Equals(right);

	public static bool operator !=(IntVector4 left, IntVector4 right) =>
		!left.Equals(right);


	/// <summary>
	/// Converts to a floating-point vector.
	/// </summary>
	public static implicit operator Vector4(IntVector4 value) =>
		new(value.X, value.Y, value.Z, value.W);

	/// <summary>
	/// Converts from a floating-point vector by truncating each component.
	/// </summary>
	public static explicit operator IntVector4(Vector4 value) =>
		new((int)value.X, (int)value.Y, (int)value.Z, (int)value.W);


	public bool Equals(IntVector4 other) =>
		(X == other.X) && (Y == other.Y) && (Z == other.Z) && (W == other.W);

	public override bool Equals(object? obj) => obj is IntVector4 other && Equals(other);

	public override int GetHashCode() => HashCode.Combine(X, Y, Z, W);

	public override string ToString() =>
		string.Format(
			CultureInfo.InvariantCulture,
			"{{X:{0} Y:{1} Z:{2} W:{3}}}",
			X,
			Y,
			Z,
			W
		);
}
