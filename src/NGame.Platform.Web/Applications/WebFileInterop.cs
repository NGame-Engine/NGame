using System.Runtime.InteropServices.JavaScript;

namespace NGame.Platform.Web.Applications;



internal static partial class WebFileInterop
{
	private const string ModuleName = "main.js";


	[JSImport("webFiles.readText", ModuleName)]
	internal static partial string? ReadText(string path);


	[JSImport("webFiles.readBase64", ModuleName)]
	internal static partial string? ReadBase64(string path);


	internal static byte[]? ReadBytes(string path)
	{
		var base64 = ReadBase64(path);
		return base64 is null ? null : Convert.FromBase64String(base64);
	}
}
