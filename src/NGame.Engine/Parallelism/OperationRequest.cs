namespace NGame.Parallelism;



public interface IOperationRequest<out TProgress, out TResult>
{
	TProgress InitialProgress { get; }
	TResult Execute(Action<TProgress> updateProgress);
}


public class OperationRequest<TProgress, TResult>(
	TProgress initialProgress,
	Func<Action<TProgress>, TResult> workLoad
)
	: IOperationRequest<TProgress, TResult>
{
	public TProgress InitialProgress { get; } = initialProgress;


	public TResult Execute(Action<TProgress> updateProgress) =>
		workLoad.Invoke(updateProgress);
}
