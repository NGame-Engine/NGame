using System.Numerics;
using NGame.Editor;

namespace NGame.Engine.Editor;



public sealed class NGameEngineEditorPlugin : IEditorPlugin
{
	private const string AudioClipDiscriminator = "NGame.Engine.AudioClip";
	private const string AudioClipIcon = "NGame.Engine.Editor.icons.audioclip.png";
	private const string CameraIcon = "NGame.Engine.Editor.icons.camera.png";
	private const string CodeIcon = "NGame.Engine.Editor.icons.code.png";


	public void Configure(IEditorPluginRegistry registry)
	{
		registry.RegisterTypeEditor(typeof(Vector2), context => CreateView(context, 2, false));
		registry.RegisterTypeEditor(typeof(Vector3), context => CreateView(context, 3, false));
		registry.RegisterTypeEditor(typeof(Vector4), context => CreateView(context, 4, false));
		registry.RegisterTypeEditor(typeof(IntVector2), context => CreateView(context, 2, true));
		registry.RegisterTypeEditor(typeof(IntVector3), context => CreateView(context, 3, true));
		registry.RegisterTypeEditor(typeof(IntVector4), context => CreateView(context, 4, true));
		var colorPicker = registry.GetService<IColorPicker>();
		registry.RegisterTypeEditor(
			typeof(Color32),
			context => new ColorEditorView(context, colorPicker)
		);

		registry.RegisterAssetIcon(AudioClipDiscriminator, AudioClipIcon);
		registry.RegisterComponentIcon(BuiltInDiscriminators.Camera, CameraIcon);
		registry.RegisterFileIcon(".cs", CodeIcon);
		registry.RegisterFilePreviewProvider(".png", CreatePngPreview);
		registry.RegisterAssetFileExtension(".png", BuiltInDiscriminators.Texture);
		registry.RegisterAssetFileExtension(".wav", AudioClipDiscriminator);
	}


	private static object CreateView(
		TypeEditorContext context,
		int componentCount,
		bool integerComponents
	) =>
		new VectorEditorView(context, componentCount, integerComponents);


	private static async Task<byte[]?> CreatePngPreview(EditorPreviewContext context)
	{
		if (!Path.GetExtension(context.FilePath).Equals(
				".png",
				StringComparison.OrdinalIgnoreCase
			)) return null;

		if (!File.Exists(context.FilePath)) return null;

		return await File.ReadAllBytesAsync(
			context.FilePath,
			context.CancellationToken
		);
	}
}
