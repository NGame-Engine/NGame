using System.Numerics;

namespace NGame.Rendering.SilkNet;



public readonly record struct RenderTarget(
	uint Framebuffer,
	int Width,
	int Height,
	Vector4 ClearColor
);
