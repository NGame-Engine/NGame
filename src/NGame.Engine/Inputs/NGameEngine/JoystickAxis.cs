#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public enum JoystickAxis
{
	Unknown = -1,

	/// <summary>The X axis</summary>
	X,

	/// <summary>The Y axis</summary>
	Y,

	/// <summary>The Z axis</summary>
	Z,

	/// <summary>The R axis</summary>
	R,

	/// <summary>The U axis</summary>
	U,

	/// <summary>The V axis</summary>
	V,

	/// <summary>The X axis of the point-of-view hat</summary>
	PovX,

	/// <summary>TheY axis of the point-of-view hat</summary>
	PovY
}
