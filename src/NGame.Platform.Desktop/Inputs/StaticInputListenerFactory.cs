using NGame.Engine;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Inputs;



internal class StaticInputListenerFactory(
	IView view,
	InputContextWrapper inputContextWrapper
) : IFactory<StaticInputListener>
{
	public StaticInputListener Create()
	{
		var staticInputListener = new StaticInputListener(view);

		foreach (var keyboard in inputContextWrapper.InputContext.Keyboards)
		{
			keyboard.KeyDown += staticInputListener.OnKeyPressed;
			keyboard.KeyUp += staticInputListener.OnKeyReleased;
		}

		return staticInputListener;
	}
}
