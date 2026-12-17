using System.Globalization;
using System.Numerics;

namespace NGame.Engine;



/// <summary>
/// A vector with three 32-bit integer components.
/// Use it for whole-number vectors, for example grid or voxel coordinates.
/// </summary>
public readonly struct IntVector3 : IEquatable<IntVector3>
{
	/// <summary>The X component.</summary>
	public readonly int X;

	/// <summary>The Y component.</summary>
	public readonly int Y;

	/// <summary>The Z component.</summary>
	public readonly int Z;


	/// <summary>A vector with all components set to zero.</summary>
	public static readonly IntVector3 Zero = new(0);

	/// <summary>A vector with all components set to one.</summary>
	public static readonly IntVector3 One = new(1);

	/// <summary>The unit vector pointing along the X axis.</summary>
	public static readonly IntVector3 UnitX = new(1, 0, 0);

	/// <summary>The unit vector pointing along the Y axis.</summary>
	public static readonly IntVector3 UnitY = new(0, 1, 0);

	/// <summary>The unit vector pointing along the Z axis.</summary>
	public static readonly IntVector3 UnitZ = new(0, 0, 1);


	/// <summary>
	/// Creates a vector with all components set to <paramref name="value"/>.
	/// </summary>
	public IntVector3(int value)
		: this(value, value, value)
	{
	}

	/// <summary>
	/// Creates a vector from its components.
	/// </summary>
	public IntVector3(int x, int y, int z)
	{
		X = x;
		Y = y;
		Z = z;
	}


	/// <summary>
	/// The squared length of the vector.
	/// Compare squared distances to avoid a square root.
	/// </summary>
	public int LengthSquared()
	{
		return (X * X) + (Y * Y) + (Z * Z);
	}


	/// <summary>
	/// Deconstructs the vector into its components.
	/// </summary>
	public void Deconstruct(out int x, out int y, out int z)
	{
		x = X;
		y = Y;
		z = Z;
	}


	public static IntVector3 operator +(IntVector3 left, IntVector3 right)
	{
		return new IntVector3(left.X + right.X, left.Y + right.Y, left.Z + right.Z);
	}

	public static IntVector3 operator -(IntVector3 left, IntVector3 right)
	{
		return new IntVector3(left.X - right.X, left.Y - right.Y, left.Z - right.Z);
	}

	public static IntVector3 operator -(IntVector3 value)
	{
		return new IntVector3(-value.X, -value.Y, -value.Z);
	}

	public static IntVector3 operator *(IntVector3 left, IntVector3 right)
	{
		return new IntVector3(left.X * right.X, left.Y * right.Y, left.Z * right.Z);
	}

	public static IntVector3 operator *(IntVector3 value, int scalar)
	{
		return new IntVector3(value.X * scalar, value.Y * scalar, value.Z * scalar);
	}

	public static IntVector3 operator *(int scalar, IntVector3 value)
	{
		return value * scalar;
	}

	public static IntVector3 operator /(IntVector3 left, IntVector3 right)
	{
		return new IntVector3(left.X / right.X, left.Y / right.Y, left.Z / right.Z);
	}

	public static IntVector3 operator /(IntVector3 value, int scalar)
	{
		return new IntVector3(value.X / scalar, value.Y / scalar, value.Z / scalar);
	}

	public static bool operator ==(IntVector3 left, IntVector3 right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(IntVector3 left, IntVector3 right)
	{
		return !left.Equals(right);
	}


	/// <summary>
	/// Converts to a floating-point vector.
	/// </summary>
	public static explicit operator Vector3(IntVector3 value)
	{
		return new Vector3(value.X, value.Y, value.Z);
	}

	/// <summary>
	/// Converts from a floating-point vector by truncating each component.
	/// </summary>
	public static explicit operator IntVector3(Vector3 value)
	{
		return new IntVector3((int)value.X, (int)value.Y, (int)value.Z);
	}


	public bool Equals(IntVector3 other)
	{
		return (X == other.X) && (Y == other.Y) && (Z == other.Z);
	}

	public override bool Equals(object? obj)
	{
		return obj is IntVector3 other && Equals(other);
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(X, Y, Z);
	}

	public override string ToString()
	{
		return string.Format(
			CultureInfo.InvariantCulture,
			"{{X:{0} Y:{1} Z:{2}}}",
			X,
			Y,
			Z
		);
	}
}
