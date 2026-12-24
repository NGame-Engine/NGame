using System.Text.Json;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Inspection;
using NGame.Editor.Core.Palettes;
using NGame.Editor.Core.Plugins;

namespace NGame.Editor.Core.Projects;



public interface ISolutionSession : IDisposable
{
	SolutionLayout Layout { get; }

	SolutionProject? MainProject { get; }

	IReadOnlyList<string> AssemblyPaths { get; }

	ProjectTypes Types { get; }
	IAssetFileIndex Assets { get; }
	IPaletteIndex Palettes { get; }

	JsonSerializerOptions JsonOptions { get; }

	IInspectorSchemaBuilder Inspector { get; }

	IEditorPluginHost Plugins { get; }
}



internal sealed class SolutionSession(
	SolutionLayout layout,
	SolutionProject? mainProject,
	IReadOnlyList<string> assemblyPaths,
	ProjectTypes types,
	AssetFileIndex assets,
	PaletteIndex palettes,
	ProjectAssemblyContext context,
	JsonSerializerOptions jsonOptions,
	EditorPluginSession plugins
) : ISolutionSession
{
	public SolutionLayout Layout { get; } = layout;
	public SolutionProject? MainProject { get; } = mainProject;
	public IReadOnlyList<string> AssemblyPaths { get; } = assemblyPaths;

	public ProjectTypes Types { get; } = types;
	public IAssetFileIndex Assets => assets;
	public IPaletteIndex Palettes => palettes;
	public JsonSerializerOptions JsonOptions { get; } = jsonOptions;
	public IEditorPluginHost Plugins => plugins;

	public IInspectorSchemaBuilder Inspector { get; } =
		new InspectorSchemaBuilder(types, assets, jsonOptions, plugins);


	public void Dispose()
	{
		palettes.Dispose();
		assets.Dispose();
		plugins.Dispose();
		context.Unload();
	}
}
