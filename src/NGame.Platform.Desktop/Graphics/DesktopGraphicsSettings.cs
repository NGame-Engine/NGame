namespace NGame.Platform.Desktop.Graphics;



public enum DesktopGraphicsBackend
{
	Auto,
	Vulkan,
	OpenGl
}



public sealed class DesktopGraphicsSettings
{
	public const string JsonKey = "NGame.Platform.Desktop:Graphics";

	public DesktopGraphicsBackend Backend { get; set; } = DesktopGraphicsBackend.Auto;
}
