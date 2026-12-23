namespace NGame.Engine;



/// <summary>
/// Naming aliases for reading an <see cref="IntVector4"/> as a color or as two 2-dimensional vectors.
/// The storage stays a plain vector; only the names change.
/// </summary>
public static class IntVector4Extensions
{
	extension(IntVector4 vector)
	{
		/// <summary>The red component. Alias for X.</summary>
		public int R => vector.X;

		/// <summary>The green component. Alias for Y.</summary>
		public int G => vector.Y;

		/// <summary>The blue component. Alias for Z.</summary>
		public int B => vector.Z;

		/// <summary>The alpha component. Alias for W.</summary>
		public int A => vector.W;

		/// <summary>The X and Y components as a vector.</summary>
		// ReSharper disable once InconsistentNaming
		public IntVector2 XY => new(vector.X, vector.Y);

		/// <summary>The Z and W components as a vector.</summary>
		// ReSharper disable once InconsistentNaming
		public IntVector2 ZW => new(vector.Z, vector.W);


		/// <summary>
		/// Returns a copy with the X and Y components replaced by <paramref name="xy"/>.
		/// </summary>
		// ReSharper disable once InconsistentNaming
		public IntVector4 WithXY(IntVector2 xy) =>
			new(xy, vector.Z, vector.W);

		/// <summary>
		/// Returns a copy with the Z and W components replaced by <paramref name="zw"/>.
		/// </summary>
		// ReSharper disable once InconsistentNaming
		public IntVector4 WithZW(IntVector2 zw) =>
			new(vector.X, vector.Y, zw.X, zw.Y);
	}
}
