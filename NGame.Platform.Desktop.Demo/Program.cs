using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Engine;
using NGame.Platform.Desktop;
using NGame.Platform.Desktop.Demo;
using NGame.Platform.Desktop.Graphics;
using NGame.Platform.Desktop.Inputs;

var builder = Host.CreateApplicationBuilder();


builder
	.AddNGame()
	.AddNGameDesktopPlatform()
	.AddJsonContext(GameJsonContext.Default)
	.AddTestEntities();


using var app = builder.Build();


app
	.UseDesktopInput()
	.UseNGame()
	.UseOpenGl2D();

NGame.Platform.Desktop.Demo.GeneratedTypes.Use(app);

app.UseTestEntities();

app.RunDesktopPlatform();
