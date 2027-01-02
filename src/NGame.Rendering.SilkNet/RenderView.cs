using System.Numerics;

namespace NGame.Rendering.SilkNet;



public readonly record struct RenderView(
	Matrix4x4 CameraView,
	Matrix4x4 CameraViewProjection
);
