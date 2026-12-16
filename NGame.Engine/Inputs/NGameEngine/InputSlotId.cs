#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



/// <summary>
/// Identifies a button or axis on an input device.
/// Well-known ids live on <see cref="InputSlots"/>; sources can mint their own
/// ids on the fly, for example <c>new InputSlotId("vr.grip")</c>.
/// </summary>
public readonly struct InputSlotId : IEquatable<InputSlotId>
{
	public InputSlotId(string value)
	{
		ArgumentNullException.ThrowIfNull(value);
		Value = value;
	}


	public string Value { get; }


	public override string ToString() =>
		Value;


	public bool Equals(InputSlotId other) =>
		StringComparer.Ordinal.Equals(Value, other.Value);


	public override bool Equals(object? obj) =>
		obj is InputSlotId other && Equals(other);


	public override int GetHashCode() =>
		StringComparer.Ordinal.GetHashCode(Value);


	public static bool operator ==(InputSlotId left, InputSlotId right) =>
		left.Equals(right);


	public static bool operator !=(InputSlotId left, InputSlotId right) =>
		!left.Equals(right);
}