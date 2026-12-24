using System.Reflection;
using System.Text;

namespace NGame.Platform.Desktop.Graphics;



internal class Resource(Type locatorType, string fileName)
{
	public Stream OpenStream() =>
		Assembly
			.GetExecutingAssembly()
			.GetManifestResourceStream($"{locatorType.Namespace!}.{fileName}")!;


	public string GetUtf8String()
	{
		using var stream = OpenStream();
		using var memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		var bytes = memoryStream.ToArray();
		return Encoding.UTF8.GetString(bytes);
	}
}
