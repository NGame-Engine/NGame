using System.Text.Json;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Documents;
using NGame.Editor.Core.History;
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
	IEditorDocumentStore Documents { get; }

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
	EditorPluginSession plugins,
	IEditorHistory history,
	IEditorMutations mutations
) : ISolutionSession
{
	public SolutionLayout Layout { get; } = layout;
	public SolutionProject? MainProject { get; } = mainProject;
	public IReadOnlyList<string> AssemblyPaths { get; } = assemblyPaths;

	public ProjectTypes Types { get; } = types;
	public IAssetFileIndex Assets => assets;
	public IPaletteIndex Palettes => palettes;
	public IEditorDocumentStore Documents { get; } =
		new EditorDocumentStore(types, jsonOptions);
	public JsonSerializerOptions JsonOptions { get; } = jsonOptions;
	public IEditorPluginHost Plugins => plugins;

	public IInspectorSchemaBuilder Inspector { get; } =
		new InspectorSchemaBuilder(types, assets, jsonOptions, plugins, mutations);


	public void Dispose()
	{
		history.FlushPending();
		history.Clear();
		Documents.Dispose();
		palettes.Dispose();
		assets.Dispose();
		plugins.Dispose();
		context.Unload();
	}
}
