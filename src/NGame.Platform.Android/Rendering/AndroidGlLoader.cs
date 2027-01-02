using System.Runtime.InteropServices;

namespace NGame.Platform.Android.Rendering;



internal static class AndroidGlLoader
{
	private const string EglLibrary = "libEGL.so";
	private const string GlesLibraryName = "libGLESv2.so";

	private static nint _glesLibrary = -1;


	[DllImport(EglLibrary, EntryPoint = "eglGetProcAddress", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint EglGetProcAddress(
		[MarshalAs(UnmanagedType.LPUTF8Str)] string procName
	);


	public static nint GetProcAddress(string procName)
	{
		var address = EglGetProcAddress(procName);
		if (address != 0) return address;

		if (_glesLibrary == -1)
		{
			try
			{
				_glesLibrary = NativeLibrary.Load(GlesLibraryName);
			}
			catch (Exception)
			{
				_glesLibrary = 0;
			}
		}

		if (_glesLibrary != 0 &&
			NativeLibrary.TryGetExport(_glesLibrary, procName, out var export))
		{
			return export;
		}

		return 0;
	}
}
