using System.Numerics;

namespace NGame.Engine;



/// <summary>
/// Naming aliases for reading a <see cref="Vector4"/> as a color or as two 2-dimensional vectors.
/// The storage stays a plain vector; only the names change.
/// </summary>
public static class Vector4Extensions
{
	extension(Vector4 vector)
	{
		/// <summary>The red component. Alias for X.</summary>
		public float R => vector.X;

		/// <summary>The green component. Alias for Y.</summary>
		public float G => vector.Y;

		/// <summary>The blue component. Alias for Z.</summary>
		public float B => vector.Z;

		/// <summary>The alpha component. Alias for W.</summary>
		public float A => vector.W;

		/// <summary>The X and Y components as a vector.</summary>
		public Vector2 XY => new(vector.X, vector.Y);

		/// <summary>The Z and W components as a vector.</summary>
		public Vector2 ZW => new(vector.Z, vector.W);


		/// <summary>
		/// Returns a copy with the X and Y components replaced by <paramref name="xy"/>.
		/// </summary>
		public Vector4 WithXY(Vector2 xy) =>
			new(xy, vector.Z, vector.W);

		/// <summary>
		/// Returns a copy with the Z and W components replaced by <paramref name="zw"/>.
		/// </summary>
		public Vector4 WithZW(Vector2 zw) =>
			vector with { Z = zw.X, W = zw.Y };
	}
}
