using NGame.Editor.App.Windows.Launcher;

namespace NGame.Editor.App.Shared;



public static class SolutionFilePicker
{
	public static OpenFileOptions CreateOptions() =>
		new()
		{
			Title = "Select solution or project to open",
			AllowMultiple = false,
			FileTypeFilter =
			[
				new FileType
				{
					Name = "NGame Solution",
					Patterns = ["*.slnx", "*.sln"],
				},
				new FileType
				{
					Name = "NGame Project",
					Patterns = ["*.csproj"],
				},
			],
			SuggestedStartLocation = null,
		};
}
