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
}
