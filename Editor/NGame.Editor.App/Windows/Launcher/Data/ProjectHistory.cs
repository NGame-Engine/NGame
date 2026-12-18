using System;
using System.Collections.Generic;

namespace NGame.Editor.App.Windows.Launcher.Data;



public class ProjectHistory
{
	public List<ProjectUsage> Entries { get; init; } = [];
}



public class ProjectUsage(ProjectId projectId)
{
	public ProjectId ProjectId { get; init; } = projectId;
	public DateTime LastUsed { get; set; }
	public Guid? LastOpenedSceneId { get; set; }
}
