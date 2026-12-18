using NGame.Editor.Core.Projects;

namespace NGame.Editor.App.Windows.ProjectSettings.ProjectSettingsWindows;



public static class ProjectSettingsDesignData
{
	public static ProjectSettingsViewModel ProjectSettingsExample { get; } =
		new(
			new SolutionLayout(
				@"C:\MyGame\MyGame.slnx",
				[
					new SolutionProject(@"C:\MyGame\MyGame.Common\MyGame.Common.csproj", false),
					new SolutionProject(@"C:\MyGame\MyGame.Act1\MyGame.Act1.csproj", false),
					new SolutionProject(@"C:\MyGame\MyGame\MyGame.csproj", false),
					new SolutionProject(@"C:\MyGame\MyGame.Desktop\MyGame.Desktop.csproj", true)
				]
			),
			@"MyGame.Desktop\MyGame.Desktop.csproj",
			_ => { }
		);
}
