namespace NGame.Inputs;



/// <summary>Unregisters the device when disposed.</summary>
public interface IInputDeviceToken : IDisposable
{
	Guid Id { get; }
}
