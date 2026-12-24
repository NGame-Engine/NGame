namespace NGame.Plugin.ImGui.NET;



/// <summary>
/// Allows game code to build ImGui windows when the plugin renders a frame.
/// </summary>
public sealed class ImGuiUI
{
	/// <summary>
	/// Raised once per rendered frame before ImGui builds its draw data.
	/// </summary>
	public event Action? Draw;


	internal void InvokeDraw() => Draw?.Invoke();
}
