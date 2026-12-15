using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyGameDesktop;
using NGame.Engine;
using NGame.Platform.Desktop;

var builder = Host.CreateApplicationBuilder();


builder
    .AddNGame()
    .AddNGameDesktopPlatform();

builder.Services.AddTransient<EntitySetup>();


using var app = builder.Build();


app
    .UseNGame()
    .UseScripts<CameraMover>()
    .UseNGameDesktopPlatform();

var testEntityAdder = app.Services.GetRequiredService<EntitySetup>();
testEntityAdder.AddEntities();

app.RunDesktopPlatform();