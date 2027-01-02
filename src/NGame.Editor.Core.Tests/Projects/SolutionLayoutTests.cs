using AwesomeAssertions;
using NGame.Editor.Core.Projects;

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

		var result = await new SolutionLayoutReader().Read(projectFilePath, _ => { });

		var layout = result.Value;
		layout.FilePath.Should().Be(projectFilePath);

		var solutionProject = layout.Projects.Should().ContainSingle().Subject;
		solutionProject.Name.Should().Be("MyGame");
		solutionProject.ProducesExecutable.Should().BeTrue();
		layout.OnlyExecutableProject.Should().Be(solutionProject);
	}


	[Fact]
	public async Task TreatsAProjectWithoutAnOutputTypeAsALibrary()
	{
		using var project = new TempProject();
		var projectFilePath = project.Write(
			"MyGame.Common.csproj",
			"""<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup /></Project>"""
		);

		var result = await new SolutionLayoutReader().Read(projectFilePath, _ => { });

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

		SolutionSessionFactory
			.ResolveMainProject(layout, null, _ => { })
			.Should()
			.Be(desktop);
	}


	[Fact]
	public void ResolveMainProject_UsesStoredExecutableProject()
	{
		var desktop = Project("MyGame.Desktop", producesExecutable: true);
		var android = Project("MyGame.Android", producesExecutable: true);
		var layout = CreateLayout(desktop, android);

		SolutionSessionFactory
			.ResolveMainProject(
				layout,
				Path.Combine("MyGame.Android", "MyGame.Android.csproj"),
				_ => { }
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
		var logged = new List<string>();

		SolutionSessionFactory
			.ResolveMainProject(
				layout,
				Path.Combine("MyGame.Common", "MyGame.Common.csproj"),
				logged.Add
			)
			.Should()
			.Be(desktop);
		logged.Should().ContainSingle();
	}


	[Fact]
	public void ResolveMainProject_FallsBackFromUnknownProjectToFirstExecutable()
	{
		var desktop = Project("MyGame.Desktop", producesExecutable: true);
		var layout = CreateLayout(desktop);
		var logged = new List<string>();

		SolutionSessionFactory
			.ResolveMainProject(
				layout,
				Path.Combine("Elsewhere", "Other", "Other.csproj"),
				logged.Add
			)
			.Should()
			.Be(desktop);
		logged.Should().ContainSingle();
	}


	[Fact]
	public void ResolveMainProject_ReturnsNullWhenSolutionHasNoExecutable()
	{
		var common = Project("MyGame.Common", producesExecutable: false);
		var layout = CreateLayout(common);

		SolutionSessionFactory
			.ResolveMainProject(layout, null, _ => { })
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


	private static SolutionProject Project(string name, bool producesExecutable) =>
		new(
			Path.Combine(GameDirectory, name, $"{name}.csproj"),
			producesExecutable
		);


	private static SolutionLayout CreateLayout(params SolutionProject[] projects) =>
		new(Path.Combine(GameDirectory, "MyGame.slnx"), projects);
}
