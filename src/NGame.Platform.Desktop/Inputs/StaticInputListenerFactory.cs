using NGame.Engine;

namespace NGame.Platform.Desktop.Inputs;



internal class StaticInputListenerFactory(
	InputContextWrapper inputContextWrapper
) : IFactory<StaticInputListener>
{
	public StaticInputListener Create()
	{
		var staticInputListener = new StaticInputListener();

		foreach (var keyboard in inputContextWrapper.InputContext.Keyboards)
		{
			keyboard.KeyDown += staticInputListener.OnKeyPressed;
			keyboard.KeyUp += staticInputListener.OnKeyReleased;
		}

		return staticInputListener;
	}
}
