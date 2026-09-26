#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



[Component(Discriminator = "NGame.Engine.Camera")]
public class Camera
{
	public float OrthographicSize { get; set; } = 10;
	public ViewType ViewType { get; set; } = ViewType.Perspective;
}



public enum ViewType
{
	Perspective,
	Orthographic
}
