using System;
using System.Collections.Generic;

namespace NGame.Editor.App.Windows.Launcher.Data;



public class SolutionHistory
{
	public List<SolutionUsage> Entries { get; init; } = [];
}



public class SolutionUsage(SolutionId solutionId)
{
	public SolutionId SolutionId { get; init; } = solutionId;
	public DateTime LastUsed { get; set; }
	public Guid? LastOpenedSceneId { get; set; }

	/// <summary>
	/// The project the editor builds, relative to the solution. Without one the
	/// editor builds every project of the solution.
	/// </summary>
	public string? MainProjectPath { get; set; }
}
