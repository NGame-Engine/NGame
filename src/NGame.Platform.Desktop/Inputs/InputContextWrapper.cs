using Silk.NET.Input;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Inputs;



/// <summary>
/// Prevent DI from disposing the input context.
/// </summary>
internal class InputContextWrapper(IView view)
{
	public IInputContext InputContext { get; } = view.CreateInput();
}
