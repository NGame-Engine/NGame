namespace NGame.Parallelism;



public interface IRunningOperation<out TProgress, out TResult>
{
	// ReSharper disable once EventNeverSubscribedTo.Global
	event Action<TProgress> ProgressUpdated;
	event Action<TResult> Completed;

	TProgress Progress { get; }
	bool IsDone { get; }
	TResult? Result { get; }
}



public class UpdatingRunningOperation<TProgress, TResult>(
	IOperationRequest<TProgress, TResult> operationRequest
) :
	IRunningOperation<TProgress, TResult>,
	IUpdatingOperation
{
	private readonly Lock _lock = new();

	private bool _hasUpdates;
	private TProgress _progress = operationRequest.InitialProgress;
	private bool _isDone;
	private TResult? _result;


	public event Action<TProgress>? ProgressUpdated;
	public event Action<TResult>? Completed;

	public TProgress Progress
	{
		get
		{
			lock (_lock)
			{
				return _progress;
			}
		}
		private set
		{
			lock (_lock)
			{
				_progress = value;
				_hasUpdates = true;
			}
		}
	}

	public bool IsDone
	{
		get
		{
			lock (_lock)
			{
				return _isDone;
			}
		}
	}

	public TResult? Result
	{
		get
		{
			lock (_lock)
			{
				return _result;
			}
		}
	}


	/// <summary>
	/// Might run in a background thread
	/// </summary>
	public void Start()
	{
		var result = operationRequest.Execute(x => Progress = x);

		lock (_lock)
		{
			_result = result;
			_isDone = true;
			_hasUpdates = true;
		}
	}


	public void UpdateStatus()
	{
		lock (_lock)
		{
			if (!_hasUpdates) return;

			_hasUpdates = false;
			ProgressUpdated?.Invoke(_progress);
			if (!_isDone) return;

			Completed?.Invoke(_result!);
		}
	}
}
