using AwesomeAssertions;
using Microsoft.Extensions.Logging;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Plugins;
using NGame.Editor.Core.Projects;
using NSubstitute;

namespace NGame.Editor.Core.Tests.Projects;



public class SolutionLayoutTests
{
	private static string GameDirectory { get; } =
		Path.Combine(Path.GetTempPath(), "ngame-solution-layout");


	[Fact]
	public async Task ReadsASingleProjectAsASolutionOfOne()
	{
		using var project = new TempProject();
		var projectFilePath = project.Write(
			"MyGame.csproj",
			"""
			<Project Sdk="Microsoft.NET.Sdk">
				<PropertyGroup>
					<OutputType>Exe</OutputType>
				</PropertyGroup>
			</Project>
			"""
		);

		var result = await CreateLayoutReader().Read(projectFilePath);

		var layout = result.Value;
		layout.FilePath.Should().Be(projectFilePath);

		var solutionProject = layout.Projects.Should().ContainSingle().Subject;
		solutionProject.Name.Should().Be("MyGame");
		solutionProject.ProducesExecutable.Should().BeTrue();
		layout.OnlyExecutableProject.Should().Be(solutionProject);
	}


	[Fact]
	public async Task ReadsExecutableProjectFromExtendedWindowsPath()
	{
		if (!OperatingSystem.IsWindows()) return;

		using var project = new TempProject();
		var projectFilePath = project.Write(
			"MyGame.csproj",
			"""
			<Project Sdk="Microsoft.NET.Sdk">
				<PropertyGroup>
					<OutputType>Exe</OutputType>
				</PropertyGroup>
			</Project>
			"""
		);
		var extendedPath = @"\\?\" + projectFilePath;

		var result = await CreateLayoutReader().Read(extendedPath);

		result.IsError.Should().BeFalse();
		var solutionProject = result.Value.Projects.Should().ContainSingle().Subject;
		solutionProject.ProducesExecutable.Should().BeTrue();
	}


	[Fact]
	public void FindsAndroidAssetProbeDirectories()
	{
		using var project = new TempProject();
		var projectDirectory = Path.Combine(project.Root, "Game");
		var targetDirectory = Path.Combine(
			projectDirectory,
			"bin",
			"Debug",
			"net10.0-android"
		);
		var assetDirectory = Path.Combine(
			projectDirectory,
			"obj",
			"Debug",
			"net10.0-android",
			"android",
			"assets",
			"arm64-v8a"
		);
		Directory.CreateDirectory(targetDirectory);
		Directory.CreateDirectory(assetDirectory);

		var directories = ProjectAssemblyContext
			.FindPlatformDependencyDirectories(Path.Combine(targetDirectory, "Game.dll"))
			.ToList();

		directories.Should().Equal(assetDirectory);
	}


	[Fact]
	public async Task TreatsAProjectWithoutAnOutputTypeAsALibrary()
	{
		using var project = new TempProject();
		var projectFilePath = project.Write(
			"MyGame.Common.csproj",
			"""<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup /></Project>"""
		);

		var result = await CreateLayoutReader().Read(projectFilePath);

		result.Value.OnlyExecutableProject.Should().BeNull();
	}


	[Fact]
	public void PicksTheOnlyExecutableProject()
	{
		var desktop = Project("MyGame.Desktop", producesExecutable: true);

		var layout = CreateLayout(desktop);

		layout.OnlyExecutableProject.Should().Be(desktop);
	}


	[Fact]
	public void HasNoOnlyExecutableProjectWhenSeveralPlatformsExist()
	{
		var desktop = Project("MyGame.Desktop", producesExecutable: true);
		var android = Project("MyGame.Android", producesExecutable: true);

		var layout = CreateLayout(desktop, android);

		layout.OnlyExecutableProject.Should().BeNull();
		layout.ExecutableProjects.Should().Equal(desktop, android);
		layout.FirstExecutableProject.Should().Be(desktop);
	}


	[Fact]
	public void FirstExecutableProject_SkipsLeadingLibraries()
	{
		var common = Project("MyGame.Common", producesExecutable: false);
		var desktop = Project("MyGame.Desktop", producesExecutable: true);
		var android = Project("MyGame.Android", producesExecutable: true);
		var layout = CreateLayout(common, desktop, android);

		layout.FirstExecutableProject.Should().Be(desktop);
	}


	[Fact]
	public void ExecutableProjects_IgnoresProjectsNotInTheSolution()
	{
		var common = Project("MyGame.Common", producesExecutable: false);
		var desktop = Project("MyGame.Desktop", producesExecutable: true);
		var layout = CreateLayout(common, desktop);

		layout.ExecutableProjects.Should().Equal(desktop);
	}


	[Fact]
	public void ResolveMainProject_DefaultsToFirstExecutableProject()
	{
		var common = Project("MyGame.Common", producesExecutable: false);
		var desktop = Project("MyGame.Desktop", producesExecutable: true);
		var android = Project("MyGame.Android", producesExecutable: true);
		var layout = CreateLayout(common, desktop, android);

		CreateSessionFactory()
			.ResolveMainProject(layout, null)
			.Should()
			.Be(desktop);
	}


	[Fact]
	public void ResolveMainProject_UsesStoredExecutableProject()
	{
		var desktop = Project("MyGame.Desktop", producesExecutable: true);
		var android = Project("MyGame.Android", producesExecutable: true);
		var layout = CreateLayout(desktop, android);

		CreateSessionFactory()
			.ResolveMainProject(
				layout,
				Path.Combine("MyGame.Android", "MyGame.Android.csproj")
			)
			.Should()
			.Be(android);
	}


	[Fact]
	public void ResolveMainProject_FallsBackFromLibraryToFirstExecutable()
	{
		var common = Project("MyGame.Common", producesExecutable: false);
		var desktop = Project("MyGame.Desktop", producesExecutable: true);
		var layout = CreateLayout(common, desktop);
		var logger = new RecordingLogger<SolutionSessionFactory>();

		CreateSessionFactory(logger)
			.ResolveMainProject(
				layout,
				Path.Combine("MyGame.Common", "MyGame.Common.csproj")
			)
			.Should()
			.Be(desktop);
		logger.Entries.Should().ContainSingle()
			.Which.Level.Should()
			.Be(LogLevel.Error);
	}


	[Fact]
	public void ResolveMainProject_FallsBackFromUnknownProjectToFirstExecutable()
	{
		var desktop = Project("MyGame.Desktop", producesExecutable: true);
		var layout = CreateLayout(desktop);
		var logger = new RecordingLogger<SolutionSessionFactory>();

		CreateSessionFactory(logger)
			.ResolveMainProject(
				layout,
				Path.Combine("Elsewhere", "Other", "Other.csproj")
			)
			.Should()
			.Be(desktop);
		logger.Entries.Should().ContainSingle()
			.Which.Level.Should()
			.Be(LogLevel.Error);
	}


	[Fact]
	public void ResolveMainProject_ReturnsNullWhenSolutionHasNoExecutable()
	{
		var common = Project("MyGame.Common", producesExecutable: false);
		var layout = CreateLayout(common);

		CreateSessionFactory()
			.ResolveMainProject(layout, null)
			.Should()
			.BeNull();
	}


	[Fact]
	public void FindsAProjectThatIsStoredRelativeToTheSolution()
	{
		var common = Project("MyGame.Common", producesExecutable: false);
		var layout = CreateLayout(common);

		layout
			.FindProject(Path.Combine("MyGame.Common", "MyGame.Common.csproj"))
			.Should()
			.Be(common);
	}


	[Fact]
	public void IgnoresAProjectThatIsNotPartOfTheSolution()
	{
		var layout = CreateLayout(Project("MyGame.Common", producesExecutable: false));

		layout
			.FindProject(Path.Combine("Elsewhere", "Other", "Other.csproj"))
			.Should()
			.BeNull();
	}


	[Fact]
	public void StoresAProjectPathRelativeToTheSolution()
	{
		var desktop = Project("MyGame.Desktop", producesExecutable: true);

		var layout = CreateLayout(desktop);

		layout
			.ToStoredPath(desktop)
			.Should()
			.Be(Path.Combine("MyGame.Desktop", "MyGame.Desktop.csproj"));
	}


	private static SolutionLayoutReader CreateLayoutReader() =>
		new(new DotNetProcess(new RecordingLogger<DotNetProcess>()));


	private static SolutionSessionFactory CreateSessionFactory(
		RecordingLogger<SolutionSessionFactory>? logger = null
	) =>
		new(
			logger ?? new RecordingLogger<SolutionSessionFactory>(),
			Substitute.For<ISolutionLayoutReader>(),
			Substitute.For<ISolutionBuilder>(),
			Substitute.For<IServiceProvider>(),
			new EditorPluginLoader(new RecordingLogger<EditorPluginLoader>()),
			Substitute.For<IEditorHistory>(),
			Substitute.For<IEditorMutations>()
		);


	private static SolutionProject Project(string name, bool producesExecutable) =>
		new(
			Path.Combine(GameDirectory, name, $"{name}.csproj"),
			producesExecutable
		);


	private static SolutionLayout CreateLayout(params SolutionProject[] projects) =>
		new(Path.Combine(GameDirectory, "MyGame.slnx"), projects);
}
