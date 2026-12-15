#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public interface IStaticInputListener
{
	bool GetKeyPressed(KeyCode keyCode);
	bool GetKeyDown(KeyCode keyCode);
	bool GetKeyReleased(KeyCode keyCode);
}



internal class NotSupportedInputListener : IStaticInputListener
{
	public bool GetKeyPressed(KeyCode keyCode) =>
		throw new NotSupportedException();


	public bool GetKeyDown(KeyCode keyCode) =>
		throw new NotSupportedException();


	public bool GetKeyReleased(KeyCode keyCode) =>
		throw new NotSupportedException();
}
