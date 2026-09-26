namespace NGame.ApplicationLifecycle;



public class DefaultInGameLifeCycle : INGameLifeCycle
{
	public event Action? Deactivated;
	public event Action? Stopped;
	public event Action? Resumed;
	public event Action<DestroyRequestedEventArgs>? DestroyRequested;
	public event Action? Destroying;

	public WindowStatus WindowStatus { get; protected set; } = WindowStatus.Starting;


	public void Deactivate()
	{
		Deactivated?.Invoke();
		WindowStatus = WindowStatus.Deactivated;
	}


	public void Stop()
	{
		if (WindowStatus == WindowStatus.Running) Deactivate();

		Stopped?.Invoke();
		WindowStatus = WindowStatus.Stopped;
	}


	public void Resume()
	{
		Resumed?.Invoke();
		WindowStatus = WindowStatus.Running;
	}


	public void RequestDestroy()
	{
		var eventArgs = new DestroyRequestedEventArgs();
		DestroyRequested?.Invoke(eventArgs);

		if (!eventArgs.IsGoingToClose) return;

		Destroy();
	}


	public void Destroy()
	{
		if (WindowStatus != WindowStatus.Stopped) Stop();
		Destroying?.Invoke();
	}
}
