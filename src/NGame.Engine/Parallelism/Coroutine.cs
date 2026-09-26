using NGame.Engine;

namespace NGame.Parallelism;



public class Coroutine(IEnumerator<Wait> enumerator, IWaitLimit waitLimit)
{
	public bool IsFinished { get; private set; }
	private IWaitLimit WaitLimit { get; set; } = waitLimit;


	public void Update(Time time)
	{
		if (!WaitLimit.IsReached(time)) return;

		if (!enumerator.MoveNext())
		{
			IsFinished = true;
			return;
		}

		var nextWait = enumerator.Current;

		WaitLimit =
			nextWait.IsRealtime
				? new RealtimeWaitLimit(time.TotalTimeUnscaled + nextWait.TimeSpan)
				: new SimulatedTimeWaitLimit(time.TotalTime + nextWait.TimeSpan);
	}
}



public interface IWaitLimit
{
	public bool IsReached(Time time);
}



public class SimulatedTimeWaitLimit(TimeSpan timeSpan) : IWaitLimit
{
	public bool IsReached(Time time) => time.TotalTime >= timeSpan;
}



public class RealtimeWaitLimit(TimeSpan timeSpan) : IWaitLimit
{
	public bool IsReached(Time time) => time.TotalTimeUnscaled >= timeSpan;
}
