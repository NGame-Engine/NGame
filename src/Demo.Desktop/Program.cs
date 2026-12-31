using Demo.Core;
using Microsoft.Extensions.Hosting;
using NGame.Platform.Desktop;
using NGame.Platform.Desktop.Audio;
using NGame.Platform.Desktop.Graphics;
using NGame.Platform.Desktop.Inputs;

var builder = Host.CreateApplicationBuilder();


builder
	.AddDemoCore()
	.AddNGameDesktopPlatform();


using var app = builder.Build();


app
	.UseDesktopInput()
	.UseDemoCore()
	.UseOpenGl2D()
	.UseOpenAlAudio()
	.RunDesktopPlatform();
