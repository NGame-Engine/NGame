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
    .UseNGameDesktopPlatform()
    // Easy layer: finds the asset, component and script types of this assembly
    // at runtime. Not compatible with native AOT; see the README for that.
    .UseNGameTypesInThisAssembly();

var testEntityAdder = app.Services.GetRequiredService<EntitySetup>();
testEntityAdder.AddEntities();

app.RunDesktopPlatform();