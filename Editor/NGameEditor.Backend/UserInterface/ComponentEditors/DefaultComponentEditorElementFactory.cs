using NGameEditor.Backend.UserInterface.ValueEditors;

namespace NGameEditor.Backend.UserInterface.ComponentEditors;



public interface IDefaultComponentEditorElementFactory : IComponentEditorElementFactory;



public class DefaultComponentEditorElementFactory(
	IEnumerable<IValueEditorFactory> valueEditorFactories
) : IDefaultComponentEditorElementFactory
{
	public Type Type { get; } = typeof(object);


	public IEnumerable<EditorElement> Create(object component)
	{
		var editablePropertyInfos =
			component
				.GetType()
				.GetProperties()
				.Where(x => x.CanRead && x.CanWrite);

		var editorElements = new List<EditorElement>();

		foreach (var propertyInfo in editablePropertyInfos)
		{
			var propertyType = propertyInfo.PropertyType;

			var factory = valueEditorFactories
				.FirstOrDefault(x => x.CanHandleType(propertyType));

			if (factory == null)
			{
				continue;
			}


			var editorElement = factory.Create(
				propertyType,
				() => propertyInfo.GetValue(component),
				x => propertyInfo.SetValue(component, x)
			);

			editorElements.Add(editorElement);
		}

		return editorElements;
	}
}
