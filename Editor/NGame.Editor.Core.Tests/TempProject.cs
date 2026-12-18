namespace NGame.Editor.Core.Tests;



/// <summary>
/// A throwaway project directory for tests that touch the file system.
/// </summary>
internal sealed class TempProject : IDisposable
{
	public string Root { get; } =
		Path.Combine(Path.GetTempPath(), $"ngame-editor-tests-{Guid.NewGuid():N}");


	public TempProject()
	{
		Directory.CreateDirectory(Root);
	}


	public string Write(string relativePath, string content)
	{
		var path = Path.Combine(Root, relativePath);
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		File.WriteAllText(path, content);

		return path;
	}


	public void Dispose()
	{
		if (Directory.Exists(Root)) Directory.Delete(Root, true);
	}
}
