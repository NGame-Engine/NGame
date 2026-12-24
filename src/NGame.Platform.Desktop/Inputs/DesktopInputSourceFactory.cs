using NGame.Engine;
using NGame.Inputs;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Inputs;



internal class DesktopInputSourceFactory(
	IInputRegistry inputRegistry,
	IInput input,
	InputContextWrapper inputContextWrapper,
	IView view
) : IFactory<DesktopInputSource>
{
	public DesktopInputSource Create()
	{
		var source =
			new DesktopInputSource(inputRegistry, input, inputContextWrapper, view);

		source.Initialize();

		return source;
	}
}
