using NGame.Editor;

namespace NGame.Editor.Core.Plugins;



public interface IEditorPluginHost
{
	bool IsCustomized(Type type);

	object? CreateView(Type type, TypeEditorContext context);
}
