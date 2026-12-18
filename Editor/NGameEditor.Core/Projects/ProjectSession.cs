using System.Text.Json;
using Microsoft.Extensions.Hosting;
using NGameEditor.Core.Assets;
using NGameEditor.Core.Inspection;

namespace NGameEditor.Core.Projects;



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
	/// The engine's asset serialization settings, so values the editor writes
	/// use the same format the game reads.
	/// </summary>
	JsonSerializerOptions JsonOptions { get; }

	IInspectorSchemaBuilder Inspector { get; }
}



internal sealed class ProjectSession(
	string projectFilePath,
	string assemblyPath,
	ProjectTypes types,
	AssetFileIndex assets,
	IHost host,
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
		host.Dispose();
		context.Unload();
	}
}
