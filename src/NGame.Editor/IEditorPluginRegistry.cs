namespace NGame.Editor;



/// <summary>
/// Receives the editor extensions a plugin registers.
/// </summary>
public interface IEditorPluginRegistry
{
	/// <summary>
	/// Replaces the editor the NGame editor normally generates for
	/// <paramref name="type"/> with an Avalonia control created on demand.
	/// </summary>
	/// <param name="type">The value type the editor handles.</param>
	/// <param name="createView">
	/// Creates an Avalonia <c>Control</c> for one edited value. The control
	/// reads and writes the value through <see cref="TypeEditorContext.Value"/>.
	/// </param>
	void RegisterTypeEditor(Type type, Func<TypeEditorContext, object> createView);

	/// <summary>
	/// Registers an icon for assets with <paramref name="discriminator"/>.
	/// </summary>
	/// <param name="discriminator">The asset discriminator to match.</param>
	/// <param name="resourceName">
	/// Manifest resource name of a square PNG embedded in the plugin assembly.
	/// 128 by 128 pixels is the standard size.
	/// </param>
	void RegisterAssetIcon(string discriminator, string resourceName);

	/// <summary>
	/// Registers an icon for components with <paramref name="discriminator"/>.
	/// </summary>
	/// <param name="discriminator">The component discriminator to match.</param>
	/// <param name="resourceName">
	/// Manifest resource name of a square PNG embedded in the plugin assembly.
	/// 128 by 128 pixels is the standard size.
	/// </param>
	void RegisterComponentIcon(string discriminator, string resourceName);

	/// <summary>
	/// Registers an icon for plain files with <paramref name="extension"/>.
	/// Asset files use their asset discriminator instead.
	/// </summary>
	/// <param name="extension">
	/// File extension to match, with or without a leading dot.
	/// Matching is case-insensitive.
	/// </param>
	/// <param name="resourceName">
	/// Manifest resource name of a square PNG embedded in the plugin assembly.
	/// 128 by 128 pixels is the standard size.
	/// </param>
	void RegisterFileIcon(string extension, string resourceName);

	/// <summary>
	/// Registers a preview provider for assets with
	/// <paramref name="discriminator"/>.
	/// </summary>
	/// <param name="discriminator">The asset discriminator to match.</param>
	/// <param name="provider">
	/// Creates a PNG preview for the asset, or returns <c>null</c> when it
	/// cannot make one.
	/// </param>
	void RegisterAssetPreviewProvider(
		string discriminator,
		EditorPreviewProvider provider
	);

	/// <summary>
	/// Registers a preview provider for files with
	/// <paramref name="extension"/>.
	/// </summary>
	/// <param name="extension">
	/// File extension to match, with or without a leading dot.
	/// Matching is case-insensitive.
	/// </param>
	/// <param name="provider">
	/// Creates a PNG preview for the file, or returns <c>null</c> when it
	/// cannot make one.
	/// </param>
	void RegisterFilePreviewProvider(
		string extension,
		EditorPreviewProvider provider
	);

	/// <summary>
	/// Declares that data files with <paramref name="extension"/> are assets
	/// with <paramref name="discriminator"/>, so the editor can create their
	/// sidecar when such a file is added to the project.
	/// </summary>
	/// <param name="extension">
	/// File extension to match, with or without a leading dot.
	/// Matching is case-insensitive.
	/// </param>
	/// <param name="discriminator">The asset discriminator for the files.</param>
	void RegisterAssetFileExtension(string extension, string discriminator);

	/// <summary>
	/// Gets a service the editor provides to plugins, or <c>null</c> when the
	/// editor does not provide it.
	/// </summary>
	T? GetService<T>() where T : class;
}
