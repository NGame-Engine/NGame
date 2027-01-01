namespace NGame.Engine;



[Component(Discriminator = BuiltInDiscriminators.Camera)]
public class Camera
{
	public float OrthographicSize { get; set; } = 10;
	public ViewType ViewType { get; set; } = ViewType.Perspective;
}



public enum ViewType
{
	Perspective,
	Orthographic,
}
