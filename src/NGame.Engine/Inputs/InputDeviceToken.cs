namespace NGame.Inputs;



internal sealed class InputDeviceToken : IInputDeviceToken
{
	private readonly InputRegistry _registry;
	private int _disposed;


	internal InputDeviceToken(InputRegistry registry, Guid id)
	{
		_registry = registry;
		Id = id;
	}


	public Guid Id { get; }


	public void Dispose()
	{
		if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
		_registry.RemoveDevice(Id);
	}
}
