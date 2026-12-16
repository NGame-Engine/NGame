#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



/// <summary>Metadata about a connected input device.</summary>
public sealed record DeviceInfo(string Name, string Kind);



/// <summary>
/// One physical input device. Buttons and axes are grouped under
/// <see cref="Id"/>; their state is read through <see cref="IInput"/>.
/// </summary>
public sealed class InputDevice
{
	internal InputDevice(Guid id, DeviceInfo info)
	{
		Id = id;
		Info = info;
	}


	public Guid Id { get; }
	public DeviceInfo Info { get; }
}
