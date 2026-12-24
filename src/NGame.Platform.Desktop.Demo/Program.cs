using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Engine;
using NGame.Platform.Desktop;
using NGame.Platform.Desktop.Demo;
using NGame.Platform.Desktop.Graphics;
using NGame.Platform.Desktop.Inputs;
using NGame.Plugin.Font;
using NGame.Plugin.ImGui.NET;
using NGame.Plugin.MyraUI;

var builder = Host.CreateApplicationBuilder();


builder
	.AddNGame()
	.AddNGameDesktopPlatform()
	.AddMyraUI()
	.AddFontPlugin()
	.AddImGuiNET()
	.AddJsonContext(GameJsonContext.Default)
	.AddTestEntities();


using var app = builder.Build();


app
	.UseDesktopInput()
	.UseNGame()
	.UseOpenGl2D()
	.UseMyraUI()
	.UseFontPlugin()
	.UseImGuiNET()
	.UseAOTNGameTypesInThisAssembly()
	.UseTestEntities();

app.RunDesktopPlatform();
