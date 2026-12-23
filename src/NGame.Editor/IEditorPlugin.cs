namespace NGame.Editor;



/// <summary>
/// Entry point of an editor plugin. The editor discovers implementations in
/// editor plugin assemblies and calls <see cref="Configure"/> once.
/// </summary>
public interface IEditorPlugin
{
	/// <summary>
	/// Registers the plugin's editor extensions with the editor.
	/// </summary>
	void Configure(IEditorPluginRegistry registry);
}
