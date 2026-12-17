using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyGameDesktop;
using NGame.Assets;
using NGame.Engine;
using NGame.Platform.Desktop;

var builder = Host.CreateApplicationBuilder();


builder
    .AddNGame()
    .AddNGameDesktopPlatform()
    .AddJsonContext(GameJsonContext.Default);

builder.Services.AddTransient<EntitySetup>();


using var app = builder.Build();


app
    .UseNGame()
    .UseNGameDesktopPlatform();

MyGameDesktop.GeneratedTypes.Use(app);

var testEntityAdder = app.Services.GetRequiredService<EntitySetup>();
testEntityAdder.AddEntities();

app.RunDesktopPlatform();