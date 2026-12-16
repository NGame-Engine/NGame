#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



/// <summary>Unregisters the device when disposed.</summary>
public sealed class InputDeviceToken : IDisposable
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
