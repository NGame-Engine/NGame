namespace NGame.Engine;



/// <summary>
/// Places the renderables on an entity into a paint layer. Lower layer numbers
/// are drawn first, so higher layers cover lower ones.
/// </summary>
[Component(Discriminator = BuiltInDiscriminators.RenderLayer)]
public struct RenderLayer()
{
	/// <summary>
	/// The layer number. Entities without this component belong to layer 0.
	/// </summary>
	public int Layer { get; set; }
}
