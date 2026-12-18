# NGame Editor

A desktop editor for NGame projects. It opens a game project's `.csproj`, builds
it, and loads the resulting assembly in-process. From then on the editor knows
the same asset and component types the game knows, because it discovers them
through the engine's own `[Asset]` and `[Component]` attributes and serializes
values with the engine's own JSON settings.

## Projects

| Project | Purpose |
| --- | --- |
| `NGameEditor.Core` | The project model: building and loading a project, type discovery, the asset file index, prefab documents, the inspector schema, and the scene preview. No UI. |
| `NGameEditor.App` | The Avalonia front end: launcher, project window, file browser, hierarchy, inspector, asset picker, scene preview, logs and progress. |
| `NGameEditor.Core.Tests` | Tests for the project model. |
| `NGameEditor.App.Tests` | Tests for the view models. |

## How the editor reaches a game project

There is no background service and no inter-process communication. The editor
builds the project with `dotnet build`, reads the output assembly path with
`dotnet msbuild -getProperty:TargetPath`, and loads that assembly into a
collectible `AssemblyLoadContext`. Assemblies the editor already has are shared
with it, so an asset of the project is an `Asset` on both sides.

The reference graph of the project is walked, and every assembly that uses NGame
contributes its types. A plugin assembly therefore adds its own assets and
components to the editor without any extra setup.

## Editing model

An asset file stays JSON while it is open. The inspector reads the CLR type of a
component to decide which editors to show, but every edit writes into the JSON
document. Properties the editor does not recognize, and components whose type is
not loaded, survive a save untouched.

Asset-typed properties are edited as references. The asset picker lists the
sidecars of the requested discriminator and writes a `{ "$asset": ..., "Id": ... }`
reference, so the editor never has to load a texture to edit a sprite.

Prefab assets open into the hierarchy, which shows the entity tree of the file.
Other asset files open into the inspector, and their edits are saved immediately.
A prefab is saved with `Ctrl+S` or Scenes > Save.

## Reloading

Source changes are not picked up automatically. Project > Reload rebuilds the
project and loads it again. Asset file changes are watched and refresh the file
browser and the asset index on their own.

## Scene preview

The preview draws the prefab with the same transform and sprite rectangle math
the engine renders with. It is a software 2D preview, not the game's renderer:
it shows sprites and tile maps, applies the camera of the scene, and supports
panning with W, A, S and D.
