using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Platform.Desktop;
using NGame.Platform.Desktop.Demo;
using NGame.Platform.Desktop.Graphics;
using NGame.Platform.Desktop.Inputs;
using NGame.Scripts;

var builder = Host.CreateApplicationBuilder();


builder
	.AddNGame()
	.AddNGameDesktopPlatform()
	.AddTestEntities();


using var app = builder.Build();


app
	.UseDesktopInput()
	.UseNGame()
	.UseSystem<IScriptSystem<CameraMover>, CameraMover>()
	.UseComponentSerializer<CameraMover>()
	.UseOpenGl2D()
	.UseTestEntities()
	.RunDesktopPlatform();
