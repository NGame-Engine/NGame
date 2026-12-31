using AwesomeAssertions;
using DynamicData;
using NGame.Editor.App.Widgets.Progress.Data;

namespace NGame.Editor.App.Tests.Widgets;



public class ProgressTests
{
	[Fact]
	public void NotifiesWhenProgressChanges()
	{
		var service = new EditorProcessService();
		var process = service.ShowProcess("Building", progress: 0.1);

		var notified = false;
		process.PropertyChanged += (_, _) => notified = true;

		process.UpdateProgress(0.5);

		notified.Should().BeTrue();
		process.Progress.Should().Be(0.5);
	}


	[Fact]
	public void ObserveProcessesEmitsAddsAndRemoves()
	{
		var service = new EditorProcessService();
		var changes = new List<IChangeSet<EditorProcess>>();
		service.ObserveProcesses().Subscribe(changes.Add);

		var process = service.ShowProcess("Building");
		process.Dispose();

		var flattened = changes.SelectMany(changeSet => changeSet).ToList();
		flattened.Count(change => change.Reason == ListChangeReason.Add).Should().Be(1);
		flattened.Count(change => change.Reason == ListChangeReason.Remove).Should().Be(1);
	}
}
