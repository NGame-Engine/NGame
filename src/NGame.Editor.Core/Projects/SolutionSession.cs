using System.Text.Json;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Inspection;

namespace NGame.Editor.Core.Projects;



public interface ISolutionSession : IDisposable
{
	SolutionLayout Layout { get; }

	SolutionProject? MainProject { get; }

	IReadOnlyList<string> AssemblyPaths { get; }

	ProjectTypes Types { get; }
	IAssetFileIndex Assets { get; }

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
