using NGame.Engine;
using NGame.UpdateLoop;

namespace NGame.Parallelism;



public class CoroutineUpdater(Time time) : IUpdateable
{
	private readonly List<Coroutine> _coroutines = [];


	public void StartCoroutine(IEnumerator<Wait> enumerator)
	{
		var waitLimit = new SimulatedTimeWaitLimit(time.TotalTime);
		var coroutine = new Coroutine(enumerator, waitLimit);
		_coroutines.Add(coroutine);
	}


	public void Update()
	{
		foreach (var coroutine in _coroutines)
		{
			coroutine.Update(time);
		}

		_coroutines.RemoveAll(x => x.IsFinished);
	}
}
