namespace NGame.Parallelism;



public interface IContinuationQueue
{
	void Enqueue(Action action);
	bool IsSimulatedTimeReached(TimeSpan target);
	bool IsRealtimeReached(TimeSpan target);


	void RegisterSimulatedTimeAwaiter(
		TimeSpan targetTime,
		Action continuation
	);


	void RegisterRealtimeAwaiter(TimeSpan targetTime, Action continuation);
	void Update();
}
