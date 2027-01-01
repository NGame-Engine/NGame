using System.Security.Cryptography;
using System.Text;

namespace NGame.Tooling;



// Derives asset ids from the pack name and the sidecar path, so a regenerated
// sidecar gets the same id on every machine and checkout. Either separator
// gives the same id.
public static class AssetIdFactory
{
	private const string Namespace = "ngame-asset/v1";


	public static Guid Create(string packName, string jsonFilePath)
	{
		var name = Encoding.UTF8.GetBytes(
			$"{Namespace}\n{packName}\n{NormalizePath(jsonFilePath)}"
		);

		var hash = SHA1.HashData(name);
		var bytes = hash.AsSpan(0, 16).ToArray();

		// Guid keeps the version and variant nibbles in mixed-endian positions.
		bytes[7] = (byte)((bytes[7] & 0x0F) | 0x50);
		bytes[8] = (byte)((bytes[8] & 0x3F) | 0x80);

		return new Guid(bytes);
	}


	private static string NormalizePath(string path) =>
		path.Replace('\\', '/').TrimStart('/');
}
