using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Platform.Desktop;
using NGame.Platform.Desktop.Demo;
using NGame.Scripts;

var builder = Host.CreateApplicationBuilder();


builder
	.AddNGame()
	.AddNGameDesktopPlatform()
	.AddTestEntities();


using var app = builder.Build();


app
	.UseNGame()
	.UseSystem<IScriptSystem<CameraMover>, CameraMover>()
	.UseNGameDesktopPlatform()
	.UseTestEntities()
	.RunDesktopPlatform();
