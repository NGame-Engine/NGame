using NGame.Engine;
using NGame.Inputs;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Inputs;



internal class DesktopInputSourceFactory(
	IInputRegistry inputRegistry,
	InputContextWrapper inputContextWrapper,
	IView view
) : IFactory<DesktopInputSource>
{
	public DesktopInputSource Create()
	{
		var source =
			new DesktopInputSource(inputRegistry, inputContextWrapper, view);

		source.Initialize();

		return source;
	}
}
