using System;
using Avalonia.Threading;

namespace NGameEditor.App.Shared;



public interface IUiThreadDispatcher
{
	void DoOnUiThread(Action action);
}



public class UiThreadDispatcher(IDispatcher dispatcher) : IUiThreadDispatcher
{
	public void DoOnUiThread(Action action)
	{
		dispatcher.Post(action);
	}
}
