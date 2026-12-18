namespace NGameEditor.Backend.InterProcessCommunication;



public interface IRenderThreadDispatcher
{
	void Run();
	void Dispatch(Action action);
	void Stop();
}



public class RenderThreadDispatcher : IRenderThreadDispatcher
{
	private readonly Queue<Action> _actions = new();
	private readonly object _lock = new();

	private bool _isStopped;


	public void Run()
	{
		while (_isStopped == false)
		{
			var action = GetNextAction();
			action?.Invoke();
			Thread.Sleep(0);
		}
	}


	private Action? GetNextAction()
	{
		lock (_lock)
		{
			return
				_actions.Count == 0
					? null
					: _actions.Dequeue();
		}
	}


	public void Dispatch(Action action)
	{
		lock (_lock)
		{
			_actions.Enqueue(action);
		}
	}


	public void Stop()
	{
		lock (_lock)
		{
			_isStopped = true;
		}
	}
}
