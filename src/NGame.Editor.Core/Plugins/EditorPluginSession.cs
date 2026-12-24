namespace NGame.Editor.Core.Plugins;



internal sealed class EditorPluginSession(IServiceProvider? services = null)
	: IEditorPluginRegistry, IEditorPluginHost, IDisposable
{
	private readonly Dictionary<Type, Func<TypeEditorContext, object>> _views = [];


	public bool IsCustomized(Type type) => _views.ContainsKey(type);


	public object? CreateView(Type type, TypeEditorContext context) =>
		_views.TryGetValue(type, out var createView) ? createView(context) : null;


	public void RegisterTypeEditor(Type type, Func<TypeEditorContext, object> createView)
	{
		if (!_views.TryAdd(type, createView))
		{
			throw new InvalidOperationException(
				$"An editor plugin already handles '{type.FullName}'"
			);
		}
	}


	public T? GetService<T>() where T : class =>
		services?.GetService(typeof(T)) as T;


	public void Dispose() => _views.Clear();
}
