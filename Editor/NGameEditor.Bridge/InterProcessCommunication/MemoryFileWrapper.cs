using System.IO.MemoryMappedFiles;
using Microsoft.Win32.SafeHandles;

namespace NGameEditor.Bridge.InterProcessCommunication;



public class MemoryFileWrapper : IDisposable
{
	private readonly FileStream _fileStream;
	private readonly MemoryMappedFile _memoryMappedFile;
	private readonly MemoryMappedViewAccessor _memoryMappedViewAccessor;


	public MemoryFileWrapper(string memoryFilePath, int size)
	{
		Size = size;

		_fileStream = new FileStream(memoryFilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite);

		_memoryMappedFile = MemoryMappedFile.CreateFromFile(
			_fileStream,
			null,
			size,
			MemoryMappedFileAccess.ReadWrite,
			HandleInheritability.None,
			true
		);

		_memoryMappedViewAccessor = _memoryMappedFile.CreateViewAccessor();
	}


	public int Size { get; }


	public MemoryFileLock Lock() =>
		new(_memoryMappedViewAccessor.SafeMemoryMappedViewHandle);


	public void Dispose()
	{
		_memoryMappedFile.Dispose();
		_memoryMappedViewAccessor.Dispose();
		_fileStream.Dispose();
	}
}



public sealed class MemoryFileLock : IDisposable
{
	private readonly SafeMemoryMappedViewHandle _safeMemoryMappedViewHandle;


	public unsafe MemoryFileLock(SafeMemoryMappedViewHandle safeMemoryMappedViewHandle)
	{
		_safeMemoryMappedViewHandle = safeMemoryMappedViewHandle;
		byte* memoryFilePointer = null;
		safeMemoryMappedViewHandle.AcquirePointer(ref memoryFilePointer);
		Address = (IntPtr)memoryFilePointer;
	}


	public IntPtr Address { get; }


	public void Dispose()
	{
		_safeMemoryMappedViewHandle.ReleasePointer();
	}
}
