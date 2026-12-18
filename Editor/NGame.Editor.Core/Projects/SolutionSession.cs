using System.Text.Json;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Inspection;

namespace NGame.Editor.Core.Projects;



/// <summary>
/// A game the editor has built and loaded. It owns the loaded assemblies, so
/// disposing it releases them again.
/// </summary>
public interface ISolutionSession : IDisposable
{
	SolutionLayout Layout { get; }

	/// <summary>
	/// The project the editor built, or <c>null</c> when it built every project
	/// of the solution.
	/// </summary>
	SolutionProject? MainProject { get; }

	/// <summary>
	/// The assemblies the built projects produced, in the order they were built.
	/// </summary>
	IReadOnlyList<string> AssemblyPaths { get; }

	ProjectTypes Types { get; }
	IAssetFileIndex Assets { get; }

	/// <summary>
	/// Serialization settings composed from what the game and its plugins
	/// contribute, so a value the editor writes has the format the game reads.
	/// </summary>
	JsonSerializerOptions JsonOptions { get; }

	IInspectorSchemaBuilder Inspector { get; }
}



internal sealed class SolutionSession(
	SolutionLayout layout,
	SolutionProject? mainProject,
	IReadOnlyList<string> assemblyPaths,
	ProjectTypes types,
	AssetFileIndex assets,
	ProjectAssemblyContext context,
	JsonSerializerOptions jsonOptions
) : ISolutionSession
{
	public SolutionLayout Layout { get; } = layout;
	public SolutionProject? MainProject { get; } = mainProject;
	public IReadOnlyList<string> AssemblyPaths { get; } = assemblyPaths;

	public ProjectTypes Types { get; } = types;
	public IAssetFileIndex Assets => assets;
	public JsonSerializerOptions JsonOptions { get; } = jsonOptions;

	public IInspectorSchemaBuilder Inspector { get; } =
		new InspectorSchemaBuilder(types, assets, jsonOptions);


	public void Dispose()
	{
		assets.Dispose();
		context.Unload();
	}
}
