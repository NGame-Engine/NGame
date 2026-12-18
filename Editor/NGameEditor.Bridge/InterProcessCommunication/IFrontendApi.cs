using NGameEditor.Bridge.Projects;

namespace NGameEditor.Bridge.InterProcessCommunication;



public class BackendStartedInfo(int port)
{
	public int Port { get; init; } = port;
}



public interface IFrontendApi
{
	void NotifyBackendRunningOnPort(BackendStartedInfo backendStartedInfo);
	void SetProjectInformation(ProjectInformation projectInformation);
	void NotifySceneViewRendered();
}
