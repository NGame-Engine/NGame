namespace NGameEditor.Bridge.Scenes;



public class EntityDescription(
	Guid id,
	string name,
	List<ComponentDescription> components
)
{
	public Guid Id { get; } = id;
	public string Name { get; } = name;
	public List<ComponentDescription> Components { get; } = components;
}
