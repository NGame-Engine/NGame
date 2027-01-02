using System.Numerics;

namespace NGame.Rendering.Vulkan.Base;



public readonly record struct ByteSize :
	IComparable<ByteSize>,
	IComparisonOperators<ByteSize, ByteSize, bool>,
	IModulusOperators<ByteSize, ByteSize, ByteSize>,
	IAdditionOperators<ByteSize, ByteSize, ByteSize>,
	ISubtractionOperators<ByteSize, ByteSize, ByteSize>
{
	private readonly ulong _inByte;


	private ByteSize(ulong InByte)
	{
		_inByte = InByte;
	}


	public static readonly ByteSize Zero = new(0);

	public ulong InByte => _inByte;
	public ulong InKibiByte => InByte / 1024;
	public ulong InMebiByte => InByte / 1024 / 1024;


	public static ByteSize FromByte(ulong @byte) => new(@byte);
	public static ByteSize FromKibiByte(ulong kibiByte) => new(kibiByte * 1024);
	public static ByteSize FromMebiByte(ulong mebiByte) => FromKibiByte(mebiByte * 1024);
	public static ByteSize FromGibiByte(ulong mebiByte) => FromMebiByte(mebiByte * 1024);

	public static ByteSize Min(ByteSize a, ByteSize b) => a > b ? b : a;
	public static ByteSize Max(ByteSize a, ByteSize b) => a > b ? a : b;


	public static implicit operator ByteSize(ulong byteSize) => FromByte(byteSize);


	public static ByteSize operator +(ByteSize a, ByteSize b) =>
		new(checked(a.InByte + b.InByte));


	public static ByteSize operator -(ByteSize a, ByteSize b) =>
		new(checked(a.InByte - b.InByte));


	public static ByteSize operator %(ByteSize a, ByteSize b) =>
		new(a.InByte % b.InByte);


	public static bool operator <(ByteSize a, ByteSize b) => a.InByte < b.InByte;
	public static bool operator >(ByteSize a, ByteSize b) => a.InByte > b.InByte;
	public static bool operator <=(ByteSize a, ByteSize b) => a.InByte <= b.InByte;
	public static bool operator >=(ByteSize a, ByteSize b) => a.InByte >= b.InByte;


	public ByteSize AlignDown(ByteSize alignment) =>
		alignment == Zero || InByte % alignment.InByte == 0UL
			? InByte
			: (InByte / alignment.InByte) * alignment.InByte;


	public ByteSize AlignUp(ByteSize alignment) =>
		alignment == Zero || InByte % alignment.InByte == 0UL
			? InByte
			: checked(
				(InByte + alignment.InByte - 1UL)
				/ alignment.InByte
				* alignment.InByte
			);


	public override string ToString() =>
		InByte switch
		{
			> 1024 * 1024 * 1024 => $"{(InMebiByte / 1024f):F2} GiB",
			> 1024 * 1024 => $"{(InKibiByte / 1024f):F2} MiB",
			> 1024 => $"{(InByte / 1024f):F2} KiB",
			_ => $"{InByte} B"
		};


	public int CompareTo(ByteSize other) => InByte.CompareTo(other.InByte);


	public void Deconstruct(out ulong inByte)
	{
		inByte = this._inByte;
	}
}

