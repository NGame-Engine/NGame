using System.Reflection;
using Microsoft.Extensions.Logging;
using NGameEditor.Backend.Files;
using NGameEditor.Bridge.InterProcessCommunication;
using NGameEditor.Bridge.Setup;

namespace NGameEditor.Backend.Projects;



public interface IProjectDefinitionFactory
{
	ProjectDefinition Create();
}



[Obsolete("Fake class to keep compile working")]
public class AssetTypeEntry
{
	public required Type SubType { get; set; }
}

[Obsolete]
public class ProjectDefinitionFactory(
	ILogger<ProjectDefinitionFactory> logger,
	BackendApplicationArguments backendApplicationArguments,
	ISolutionConfigurationReader solutionConfigurationReader,
	IEnumerable<AssetTypeEntry> assetTypeEntries
)
	: IProjectDefinitionFactory
{
	public ProjectDefinition Create()
	{
		var solutionFile = backendApplicationArguments.SolutionFilePath;
		var solutionFilePath = solutionFile.ToAbsoluteFilePath();

		var configurationResult = solutionConfigurationReader.Read(solutionFile);
		if (configurationResult.HasError)
		{
			throw new InvalidOperationException(configurationResult.CombineErrorTitles());
		}

		var solutionConfigurationJsonModel = configurationResult.SuccessValue!;

		var solutionDirectory = solutionFilePath.ParentDirectory;
		var relativeGameProjectFile = solutionConfigurationJsonModel.GameProjectFile;
		var gameProjectFile = solutionDirectory.CombineFile(relativeGameProjectFile);
		var relativeEditorProjectFile = solutionConfigurationJsonModel.EditorProjectFile;
		var editorProjectFile = solutionDirectory.CombineFile(relativeEditorProjectFile);


		var assembly = Assembly.GetEntryAssembly()!;
		logger.LogDebug("Creating project definition from {Assembly}", assembly.FullName);


		var assetTypes = assetTypeEntries
			.Select(x => x.SubType)
			.Distinct()
			.ToList();
		logger.LogDebug("Found {Count} assets", assetTypes.Count);


		var componentTypes = new List<Type>();
		logger.LogDebug("Found {Count} components", componentTypes.Count);


		return new ProjectDefinition(
			solutionFilePath,
			gameProjectFile,
			editorProjectFile,
			assetTypes,
			componentTypes
		);
	}
}
