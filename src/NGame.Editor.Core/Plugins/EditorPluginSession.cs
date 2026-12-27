using NGame.Editor;
using NGame.Editor.Core.Icons;

namespace NGame.Editor.Core.Plugins;



internal sealed class EditorPluginSession(
	IServiceProvider? services = null,
	IEditorIconLibrary? icons = null
) : IEditorPluginHost, IDisposable
{
	private readonly Dictionary<Type, Func<TypeEditorContext, object>> _views = [];
	private readonly Dictionary<string, EditorPreviewProvider> _assetPreviewProviders = [];
	private readonly Dictionary<string, EditorPreviewProvider> _filePreviewProviders = [];
	private readonly Dictionary<string, string> _assetDiscriminatorsByExtension = [];
	private readonly IEditorIconLibrary _icons = icons ?? new EditorIconLibrary();


	public bool IsCustomized(Type type) => _views.ContainsKey(type);


	public object? CreateView(Type type, TypeEditorContext context) =>
		_views.TryGetValue(type, out var createView) ? createView(context) : null;


	public EditorPreviewProvider? FindAssetPreviewProvider(string discriminator) =>
		_assetPreviewProviders.GetValueOrDefault(discriminator);


	public EditorPreviewProvider? FindFilePreviewProvider(string extension) =>
		_filePreviewProviders.GetValueOrDefault(
			EditorIconLibrary.NormalizeExtension(extension)
		);


	public string? FindAssetDiscriminatorForExtension(string extension) =>
		_assetDiscriminatorsByExtension.GetValueOrDefault(
			EditorIconLibrary.NormalizeExtension(extension)
		);


	public void RegisterTypeEditor(Type type, Func<TypeEditorContext, object> createView)
	{
		if (!_views.TryAdd(type, createView))
		{
			throw new InvalidOperationException(
				$"An editor plugin already handles '{type.FullName}'"
			);
		}
	}


	public void RegisterIcon(EditorIconKind kind, string key, byte[] pngBytes) =>
		_icons.Register(kind, key, pngBytes);


	public void RegisterIcon(
		EditorIconKind kind,
		string key,
		byte[] pngBytes,
		string source
	) =>
		_icons.Register(kind, key, pngBytes, source);


	public void RegisterAssetPreviewProvider(
		string discriminator,
		EditorPreviewProvider provider
	) =>
		_assetPreviewProviders[discriminator] = provider;


	public void RegisterFilePreviewProvider(
		string extension,
		EditorPreviewProvider provider
	) =>
		_filePreviewProviders[EditorIconLibrary.NormalizeExtension(extension)] =
			provider;


	public void RegisterAssetFileExtension(string extension, string discriminator) =>
		_assetDiscriminatorsByExtension[
			EditorIconLibrary.NormalizeExtension(extension)
		] = discriminator;


	public T? GetService<T>() where T : class =>
		services?.GetService(typeof(T)) as T;


	public void Dispose()
	{
		_views.Clear();
		_assetPreviewProviders.Clear();
		_filePreviewProviders.Clear();
		_assetDiscriminatorsByExtension.Clear();
	}
}
