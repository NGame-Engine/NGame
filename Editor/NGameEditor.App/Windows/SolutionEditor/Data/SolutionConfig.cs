using NGameEditor.App.Windows.Launcher.Data;
using Singulink.IO;

namespace NGameEditor.App.Windows.SolutionEditor.Data;



public class SolutionConfig(SolutionId solutionId, IAbsoluteFilePath editorProject)
{
	public SolutionId SolutionId { get; } = solutionId;
	public IAbsoluteFilePath EditorProject { get; } = editorProject;
}
