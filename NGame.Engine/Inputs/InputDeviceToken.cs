namespace NGame.Inputs;



internal sealed class InputDeviceToken : IInputDeviceToken
{
	private readonly InputRegistry _registry;
	private readonly Guid _id;
	private int _disposed;


	internal InputDeviceToken(InputRegistry registry, Guid id)
	{
		_registry = registry;
		_id = id;
	}


	public Guid Id => _id;


	public void Dispose()
	{
		if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
		_registry.RemoveDevice(_id);
	}
}
