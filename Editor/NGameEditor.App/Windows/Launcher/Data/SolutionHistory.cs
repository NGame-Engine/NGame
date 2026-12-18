using System;
using System.Collections.Generic;

namespace NGameEditor.App.Windows.Launcher.Data;



public class SolutionHistory
{
	public List<SolutionUsage> Entries { get; init; } = [];
}



public class SolutionUsage(SolutionId solutionId)
{
	public SolutionId SolutionId { get; init; } = solutionId;
	public DateTime LastUsed { get; set; }
	public Guid? LastOpenedSceneId { get; set; }
}
