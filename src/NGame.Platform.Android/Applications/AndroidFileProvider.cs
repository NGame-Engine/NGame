using System.Collections;
using Android.Content.Res;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Primitives;

namespace NGame.Platform.Android.Applications;



public class AndroidFileProvider(AssetManager assetManager) : IFileProvider
{
	public IFileInfo GetFileInfo(string subpath) =>
		new AssetManagerFileInfo(assetManager, subpath);


	public IDirectoryContents GetDirectoryContents(string subpath) =>
		new AssetManagerDirectoryContents(assetManager, subpath);


	public IChangeToken Watch(string filter) =>
		throw new NotSupportedException("Unable to watch files on Android");
}



public class AssetManagerDirectoryContents(
	AssetManager assetManager,
	string subpath
) : IDirectoryContents
{
	public IEnumerator<IFileInfo> GetEnumerator() =>
		assetManager
			.List(subpath)!
			.Select(x =>
				new AssetManagerFileInfo(
					assetManager,
					Path.Combine(subpath, x)
				)
			)
			.GetEnumerator();


	IEnumerator IEnumerable.GetEnumerator() =>
		GetEnumerator();


	public bool Exists =>
		assetManager
			.List(Path.GetDirectoryName(subpath)!)
			?.Contains(Path.GetFileName(subpath))
		?? false;
}



public class AssetManagerFileInfo(
	AssetManager assetManager,
	string subpath
) : IFileInfo
{
	public bool Exists =>
		assetManager
			.List(Path.GetDirectoryName(subpath)!)
			?.Contains(Path.GetFileName(subpath))
		?? false;

	public long Length =>
		assetManager
			.OpenFd(subpath)
			.Length;

	public string? PhysicalPath => null;

	public string Name =>
		Path.GetFileName(subpath);

	public DateTimeOffset LastModified =>
		DateTimeOffset.UnixEpoch;

	public bool IsDirectory
	{
		get
		{
			try
			{
				return assetManager.List(subpath)?.Length > 0;
			}
			catch
			{
				return false;
			}
		}
	}


	public Stream CreateReadStream() =>
		assetManager.Open(subpath);
}
