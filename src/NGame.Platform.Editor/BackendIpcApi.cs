namespace NGame.Platform.Editor;



public interface IBackendIpcApi
{
	static string PortPrefix =>
		"NGameEditor Backend running on port ";

	Version GetPluginVersion();
}



public class BackendIpcApi : IBackendIpcApi
{
	public Version GetPluginVersion() =>
		typeof(BackendIpcApi).Assembly.GetName().Version!;
}
