[![Tests](https://github.com/NGame-Engine/NGame/actions/workflows/run-tests.yaml/badge.svg)](https://github.com/NGame-Engine/NGame/actions/workflows/run-tests.yaml)

# NGame
NGame is a game engine framework that uses dotnet to let people contribute on their own terms.


# Quick Start

```
dotnet new console
dotnet add package NGame.Platform.Desktop
dotnet add package Microsoft.Extensions.Hosting
```

NGame uses Microsoft.Extensions.Hosting to provide basic application structure.

A standard setup for a Program.cs would look like this:
```csharp
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Engine.Scripts;
using NGame.Platform.Desktop;
using NGame.Platform.Desktop.Demo;

var builder = Host.CreateApplicationBuilder();

builder
	.AddNGame()
	.AddNGameDesktopPlatform();

using var app = builder.Build();

app
	.UseNGame()
	.UseNGameDesktopPlatform()
	.RunDesktopPlatform();

```


# Packages generated from this repository

## NGame.Engine
NGame.Engine is the minimum baseline to even be considered part of the framework. It provides:

- Asset handling
- The basic update loop
- The core ECS (Entity Component System) mechanism
- Definitions for some basic assets and components

## NGame.Platform.\*
The NGame.Platform.\* packages are default implementations that allows running on the respective platform. These usually focus on access to hardware, like input and rendering, as these tend to be platform specific.

## NGame.Plugin.\*
The NGame.Plugin.\* packages provide optional features on top of the engine contracts. They do not depend on a platform, so the same plugin runs on every platform that implements the contracts.

- `NGame.Plugin.MyraUI` adds the Myra user interface toolkit with the `GuiRenderer` component and the `.xmmp` XML asset format. Add it with `AddMyraUI()` and `UseMyraUI()`.
- `NGame.Plugin.Font` adds text rendering with the `FontRenderer` component and `Font` asset. Add it with `AddFontPlugin()` and `UseFontPlugin()`.
- `NGame.Plugin.ImGui.NET` adds ImGui.NET with the `ImGuiRenderer` component and `ImGuiUI.Draw` callback. Add it with `AddImGuiNET()` and `UseImGuiNET()`.
