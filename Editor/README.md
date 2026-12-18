# NGame Editor

A desktop editor for NGame projects. It opens a game project's `.csproj`, builds
it, and loads the resulting assembly in-process. From then on the editor knows
the same asset and component types the game knows, because it discovers them
through the `[Asset]` and `[Component]` attributes of `NGame.Contracts` and
serializes values with the formats the loaded assemblies contribute.

The editor depends on `NGame.Contracts` and on nothing else from NGame. That is
the assembly a project's own engine version also depends on, so one editor build
can open projects built against different NGame versions, as long as they share
a contracts version.

## Projects

| Project | Purpose |
| --- | --- |
| `NGame.Editor.Core` | The project model: building and loading a project, type discovery, the asset file index, prefab documents, the inspector schema, and the scene preview. No UI. |
| `NGame.Editor.App` | The Avalonia front end: launcher, project window, file browser, hierarchy, inspector, asset picker, scene preview, logs and progress. |
| `NGame.Editor.Core.Tests` | Tests for the project model. |
| `NGame.Editor.App.Tests` | Tests for the view models. |

## How the editor reaches a game project

There is no background service and no inter-process communication. The editor
builds the project with `dotnet build`, reads the output assembly path with
`dotnet msbuild -getProperty:TargetPath`, and loads that assembly into a
collectible `AssemblyLoadContext`. Assemblies the editor already has are shared
with it, so an asset of the project is an `Asset` on both sides.

The reference graph of the project is walked, and every assembly that uses NGame
contributes its types. A plugin assembly therefore adds its own assets and
components to the editor without any extra setup.

Each of those assemblies is also asked for its `INGameSerializationContribution`:
the value converters and the source generated metadata it needs. The editor
composes them into one `JsonSerializerOptions`, with the reflection resolver
last, so a value is written in the format that project reads. An assembly that
declares a `JsonSerializerContext` gets exact fidelity; one that does not is
served by the reflection fallback.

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

The preview draws the prefab with the transform composition from
`NGame.Contracts`, the same one the engine renders with. It is a software 2D
preview, not the game's renderer: it shows sprites and tile maps, applies the
camera of the scene, and supports panning with W, A, S and D. It reads the
built-in renderers by their discriminator and their property names, so a
renderer from a plugin is not previewed yet.
