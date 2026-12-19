using System.Reactive.Concurrency;
using System.Threading;
using Avalonia.Threading;

namespace NGame.Editor.App.NGameAvalonia;



// ReactiveUI 28 replaced the System.Reactive IScheduler with its own sequencer
// type, so the pipelines the editor still writes with System.Reactive need a
// scheduler of their own. The editor subscribes from the UI thread, which is
// the context this captures; the Avalonia context is the fallback for the
// window that opens before the dispatcher loop installs one.
public static class UiThreadScheduler
{
	public static IScheduler Capture() =>
		new SynchronizationContextScheduler(
			SynchronizationContext.Current ?? new AvaloniaSynchronizationContext()
		);
}
