using System.Text.Json;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Inspection;

namespace NGame.Editor.Core.Projects;



/// <summary>
/// A game project the editor has built and loaded. It owns the loaded
/// assemblies, so disposing it releases them again.
/// </summary>
public interface IProjectSession : IDisposable
{
	string ProjectFilePath { get; }
	string ProjectDirectory { get; }
	string AssemblyPath { get; }

	ProjectTypes Types { get; }
	IAssetFileIndex Assets { get; }

	/// <summary>
	/// Serialization settings composed from what the project and its plugins
	/// contribute, so a value the editor writes has the format the game reads.
	/// </summary>
	JsonSerializerOptions JsonOptions { get; }

	IInspectorSchemaBuilder Inspector { get; }
}



internal sealed class ProjectSession(
	string projectFilePath,
	string assemblyPath,
	ProjectTypes types,
	AssetFileIndex assets,
	ProjectAssemblyContext context,
	JsonSerializerOptions jsonOptions
) : IProjectSession
{
	public string ProjectFilePath { get; } = projectFilePath;
	public string ProjectDirectory { get; } = Path.GetDirectoryName(projectFilePath)!;
	public string AssemblyPath { get; } = assemblyPath;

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
