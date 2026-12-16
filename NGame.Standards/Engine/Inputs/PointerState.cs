using System.Numerics;

namespace NGame.Engine;



/// <summary>
/// Per-frame state of a single pointer: a mouse cursor or one touch contact.
/// </summary>
public readonly record struct PointerState(
	Guid PointerId,
	Guid DeviceId,
	Vector2 Position,
	bool IsDown,
	bool IsPressed,
	bool IsReleased
);
