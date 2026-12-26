using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using NGame.Editor.App.Widgets.SceneHierarchies.Services;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.UnsavedChangesDialogs;

namespace NGame.Editor.App.Windows.ProjectEditor.Services;



public interface IEditorExitService
{
	Task Exit();
}



public class EditorExitService(
	IProjectEditorWindow projectEditorWindow,
	SceneState sceneState,
	ISceneSaver sceneSaver
) : IEditorExitService
{
	public async Task Exit()
	{
		var document = sceneState.Document?.Document;

		if (document is { IsDirty: true })
		{
			var choice = await AskAboutUnsavedChanges();
			if (choice == null) return;

			switch (choice.Value)
			{
				case UnsavedChangesChoice.GoBack:
					return;

				case UnsavedChangesChoice.SaveWithoutClosing:
					sceneSaver.SaveCurrentScene();
					return;

				case UnsavedChangesChoice.SaveAndClose:
					sceneSaver.SaveCurrentScene();
					if (document.IsDirty) return;
					break;
			}
		}

		Shutdown();
	}


	private async Task<UnsavedChangesChoice?> AskAboutUnsavedChanges()
	{
		var owner = projectEditorWindow.Window;
		if (owner == null) return null;

		var dialog = new UnsavedChangesDialog();
		return await dialog.ShowDialog<UnsavedChangesChoice>(owner);
	}


	private static void Shutdown()
	{
		if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
		{
			lifetime.Shutdown();
		}
	}
}
