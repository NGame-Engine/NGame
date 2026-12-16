#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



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
