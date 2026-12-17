namespace NGame.Engine;



/// <summary>
/// Naming aliases for reading an <see cref="IntVector4"/> as a color or a rectangle.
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

		/// <summary>The rectangle width. Alias for Z.</summary>
		public int Width => vector.Z;

		/// <summary>The rectangle height. Alias for W.</summary>
		public int Height => vector.W;

		/// <summary>The rectangle position. The X and Y components as a vector.</summary>
		public IntVector2 Position => new(vector.X, vector.Y);

		/// <summary>The rectangle size. The Z and W components as a vector.</summary>
		public IntVector2 Size => new(vector.Z, vector.W);


		/// <summary>
		/// Returns a copy with the X and Y components replaced by <paramref name="position"/>.
		/// </summary>
		public IntVector4 WithPosition(IntVector2 position) =>
			new(position, vector.Z, vector.W);

		/// <summary>
		/// Returns a copy with the Z and W components replaced by <paramref name="size"/>.
		/// </summary>
		public IntVector4 WithSize(IntVector2 size) =>
			new(vector.X, vector.Y, size.X, size.Y);
	}
}
