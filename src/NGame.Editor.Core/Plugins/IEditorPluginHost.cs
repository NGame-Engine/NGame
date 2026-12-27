using NGame.Editor;

namespace NGame.Editor.Core.Plugins;



public interface IEditorPluginHost
{
	bool IsCustomized(Type type);

	object? CreateView(Type type, TypeEditorContext context);

	EditorPreviewProvider? FindAssetPreviewProvider(string discriminator);

	EditorPreviewProvider? FindFilePreviewProvider(string extension);

	string? FindAssetDiscriminatorForExtension(string extension);
}
