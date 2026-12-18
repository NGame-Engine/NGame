using AwesomeAssertions;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.Core.Tests.Projects;



public class SolutionLayoutTests
{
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

		var layout = result.SuccessValue!;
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

		result.SuccessValue!.OnlyExecutableProject.Should().BeNull();
	}


	[Fact]
	public void PicksTheOnlyExecutableProject()
	{
		var desktop = new SolutionProject(@"C:\MyGame\MyGame.Desktop\MyGame.Desktop.csproj", true);

		var layout = CreateLayout(desktop);

		layout.OnlyExecutableProject.Should().Be(desktop);
	}


	[Fact]
	public void HasNoDefaultProjectWhenSeveralPlatformsExist()
	{
		var desktop = new SolutionProject(@"C:\MyGame\MyGame.Desktop\MyGame.Desktop.csproj", true);
		var android = new SolutionProject(@"C:\MyGame\MyGame.Android\MyGame.Android.csproj", true);

		var layout = CreateLayout(desktop, android);

		layout.OnlyExecutableProject.Should().BeNull();
	}


	[Fact]
	public void FindsAProjectThatIsStoredRelativeToTheSolution()
	{
		var common = new SolutionProject(@"C:\MyGame\MyGame.Common\MyGame.Common.csproj", false);
		var layout = CreateLayout(common);

		layout
			.FindProject(@"MyGame.Common\MyGame.Common.csproj")
			.Should()
			.Be(common);
	}


	[Fact]
	public void IgnoresAProjectThatIsNotPartOfTheSolution()
	{
		var layout = CreateLayout(
			new SolutionProject(@"C:\MyGame\MyGame.Common\MyGame.Common.csproj", false)
		);

		layout
			.FindProject(@"C:\Elsewhere\Other\Other.csproj")
			.Should()
			.BeNull();
	}


	[Fact]
	public void StoresAProjectPathRelativeToTheSolution()
	{
		var desktop = new SolutionProject(@"C:\MyGame\MyGame.Desktop\MyGame.Desktop.csproj", true);

		var layout = CreateLayout(desktop);

		layout
			.ToStoredPath(desktop)
			.Should()
			.Be(@"MyGame.Desktop\MyGame.Desktop.csproj");
	}


	private static SolutionLayout CreateLayout(params SolutionProject[] projects) =>
		new(@"C:\MyGame\MyGame.slnx", projects);
}
