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

	// Relative to the solution, so it survives moving the game. Without one the
	// editor builds every project.
	public string? MainProjectPath { get; set; }
}
