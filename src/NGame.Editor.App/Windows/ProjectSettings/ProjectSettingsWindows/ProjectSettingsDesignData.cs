using System.IO;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.App.Windows.ProjectSettings.ProjectSettingsWindows;



public static class ProjectSettingsDesignData
{
	private static string GameDirectory { get; } =
		Path.Combine(Path.GetTempPath(), "MyGame");


	public static ProjectSettingsViewModel ProjectSettingsExample { get; } =
		new(
			new SolutionLayout(
				Path.Combine(GameDirectory, "MyGame.slnx"),
				[
					Project("MyGame.Common", producesExecutable: false),
					Project("MyGame.Act1", producesExecutable: false),
					Project("MyGame.Act2", producesExecutable: false),
					Project("MyGame", producesExecutable: false),
					Project("MyGame.Desktop", producesExecutable: true)
				]
			),
			Path.Combine("MyGame.Desktop", "MyGame.Desktop.csproj"),
			_ => { }
		);


	private static SolutionProject Project(string name, bool producesExecutable) =>
		new(
			Path.Combine(GameDirectory, name, $"{name}.csproj"),
			producesExecutable
		);
}
