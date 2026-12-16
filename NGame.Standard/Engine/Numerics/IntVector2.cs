using System.Numerics;

namespace NGame.Engine;



public record struct IntVector2(int X, int Y)
{
	public static Vector2 operator *(IntVector2 vector2, Vector2 other) =>
		new(vector2.X * other.X, vector2.Y * other.Y);


	public static Vector2 operator /(IntVector2 vector2, Vector2 other) =>
		new(vector2.X / other.X, vector2.Y / other.Y);
};
