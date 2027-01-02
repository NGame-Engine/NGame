using System.Numerics;

namespace NGame.Rendering;



/// <summary>
/// The camera matrices a platform renderer needs for one frame.
/// </summary>
public readonly record struct CameraRenderState(
	Matrix4x4 View,
	Matrix4x4 ViewProjection
);
