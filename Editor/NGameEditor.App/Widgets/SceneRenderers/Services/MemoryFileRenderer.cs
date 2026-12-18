using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using NGameEditor.Bridge.InterProcessCommunication;

namespace NGameEditor.App.Widgets.SceneRenderers.Services;



public class MemoryFileRenderer : UserControl
{
	private readonly MemoryFileWrapper _memoryFileWrapper;
	private readonly WriteableBitmap _writeableBitmap;


	public MemoryFileRenderer(
		MemoryFileWrapper memoryFileWrapper,
		WriteableBitmap writeableBitmap,
		Rect bounds
	)
	{
		_memoryFileWrapper = memoryFileWrapper;
		_writeableBitmap = writeableBitmap;
		Bounds = bounds;
	}


	public override unsafe void Render(DrawingContext context)
	{
		Console.WriteLine($"Frame at {DateTime.Now:mm:ss} on thread {Thread.CurrentThread.ManagedThreadId}");


		using (var memoryFileLock = _memoryFileWrapper.Lock())
		using (var bitmapLock = _writeableBitmap.Lock())
		{
			Unsafe.CopyBlock(
				bitmapLock.Address.ToPointer(),
				memoryFileLock.Address.ToPointer(),
				(uint)_memoryFileWrapper.Size
			);
		}

		var bounds = new Rect(0, 0, Bounds.Width, Bounds.Height);
		context.DrawImage(_writeableBitmap, bounds);
	}
}
