using System.Drawing;
using System.Numerics;
using NGame.Engine;
using Silk.NET.Maths;

namespace NGame.Platform.Desktop;



public static class SilkMathExtensions
{
	extension(Vector2D<int> vector2D)
	{
		public Point ToPoint() => new(vector2D.X, vector2D.Y);
		public Size ToSize() => new(vector2D.X, vector2D.Y);
		public IntVector2 ToIntVector2() => new(vector2D.X, vector2D.Y);
		public Vector2 ToSystemNumerics() => new(vector2D.X, vector2D.Y);
	}



	extension(Vector2 vector2)
	{
		public Point ToPoint() => new((int)vector2.X, (int)vector2.Y);
	}
}
