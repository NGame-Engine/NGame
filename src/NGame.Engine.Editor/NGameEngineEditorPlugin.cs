using System.Numerics;
using NGame.Editor;

namespace NGame.Engine.Editor;



public sealed class NGameEngineEditorPlugin : IEditorPlugin
{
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
	}


	private static object CreateView(
		TypeEditorContext context,
		int componentCount,
		bool integerComponents
	) =>
		new VectorEditorView(context, componentCount, integerComponents);
}
