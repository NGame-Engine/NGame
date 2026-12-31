# NGame Editor

A desktop editor for NGame games. It opens a game's solution, builds it, and
loads the resulting assemblies in-process. From then on the editor knows the
same asset and component types the game knows, because it discovers them through
the `[Asset]` and `[Component]` attributes of `NGame.Contracts` and serializes
values with the formats the loaded assemblies contribute.

The editor depends on `NGame.Contracts` and on nothing else from NGame. That is
the assembly a game's own engine version also depends on, so one editor build
can open games built against different NGame versions, as long as they share a
contracts version.

Which versions count as the same one is decided by semantic versioning: the game
and the editor must agree on the major version, and the game may not need a
newer minor version than the editor offers. A game that asks for something else
is refused with a message naming both versions, before any of its types are
used. `design/contracts-versioning.md` explains the rule.

## Projects

| Project | Purpose |
| --- | --- |
| `NGame.Editor.Core` | The project model: reading a solution, building and loading it, type discovery, the asset file index, prefab documents, the inspector schema, and the scene preview. No UI. |
| `NGame.Editor.App` | The Avalonia front end: launcher, project window, file browser, hierarchy, inspector, asset picker, scene preview, logs and progress. |
| `NGame.Editor.Core.Tests` | Tests for the project model. |
| `NGame.Editor.App.Tests` | Tests for the view models. |

## Solutions and projects

A game is a solution of one or more projects: code and assets that everything
needs in one project, content split into further projects, and one head project
per target platform. The editor therefore opens a solution.

Opening a single `.csproj` stays valid and is treated as a solution that holds
exactly one project. `dotnet new ngame.desktop` produces such a project, and a
game that targets one platform needs nothing else.

## How the editor reaches a game

There is no background service and no inter-process communication. The editor
reads the projects of the solution with `dotnet sln <file> list`, builds them
with `dotnet build`, reads each output assembly path with
`dotnet msbuild -getProperty:TargetPath`, and loads those assemblies into a
collectible `AssemblyLoadContext`. Assemblies the editor already has are shared
with it, so an asset of the game is an `Asset` on both sides.

The reference graph of the built assemblies is walked, and every assembly that
uses NGame contributes its types. A game split into several projects and a
plugin assembly therefore add their own assets and components to the editor
without any extra setup.

Each of those assemblies is also asked for its `INGameSerializationContribution`:
the value converters and the source generated metadata it needs. The editor
composes them into one `JsonSerializerOptions`, with the reflection resolver
last, so a value is written in the format that game reads. An assembly that
declares a `JsonSerializerContext` gets exact fidelity; one that does not is
served by the reflection fallback.

A project that fails to build is reported in the log and skipped, so a solution
that also contains a project this machine cannot build still opens.

### The main project

Project > Settings picks the project the editor builds. Building one project
also builds everything it references, so choosing the head project of the
platform you work on is enough and the heads of the other platforms stay
untouched.

Without a chosen project the editor builds the only project of the solution that
produces an executable. A game that has several of them is built completely, and
so is one that does not produce an executable yet. The choice is stored with the
other settings of that game in the user's application data, and applies from the
next load on.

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

## Editor plugins

A game plugin can ship an editor part that replaces the generated inspector
view for a CLR type. The editor part is an assembly named by the package's
`editor/net10.0` folder, implements `IEditorPlugin` from `NGame.Editor`, and
registers an Avalonia control factory per type. The factory receives the JSON
value site, so plugin edits write into the document and mark it changed like
built-in editors do.

A plugin can also register icons and preview providers. Icons match an asset
`$asset` discriminator, a component `$type` discriminator, or a file extension
and are manifest resource names of square PNGs embedded in the plugin assembly;
128 by 128 pixels is the standard size. Preview providers match an asset
discriminator or file extension and return PNG bytes; the editor calls them off
the UI thread and caches the decoded preview. Icons are copied into the editor
while the plugin loads, so they stay available across reloads until a later load
overwrites them. A duplicate preview registration from a later plugin replaces
the earlier one. Icons from plugins that provide several icon sets are resolved
in the order set under Environment > Preferences > Icon Sets; later entries
override earlier ones. That order is stored as `icon-sets.json` in the user's
application data.

Asset metadata declares which data file extensions belong to an asset
discriminator: `AssetAttribute.DataExtensions` on the asset type, or
`AssetDataExtensionAttribute` on an assembly to add a format to an asset type
from another assembly. When a file of such an extension is dropped into the
file browser, the editor generates its `.ng.json` sidecar with NGame.Tooling,
using the same deterministic id as the game's build. `NGame.Engine` declares
`.png` as a texture and `.wav` as an audio clip.

The editor package target copies editor plugin assemblies into
`ngame-editor-plugins` beside the game output, and the editor scans those
folders after building the game. `NGame.Engine` ships its editor part this way;
it provides the vector field editors for `Vector2/3/4` and `IntVector2/3/4`, the
icons for audio clips, cameras and C# files, and the PNG preview. Editor plugins
are loaded into the game's collectible assembly context and unloaded with it on
Reload. The plugin's `NGame.Editor` major version must match the editor's and
its minor version may not be newer.

## Window layout

The project window keeps its menu bar and the log and progress bar where they
are. Everything between them is a tree of sections, and that tree belongs to the
user:

- A section is a tab list. Its `+` button lists every editor view the section
  does not show yet; picking one adds it as a tab and shows it. A section shows a
  given view at most once, but several sections may show the same view.
- A tab moves to another section by dragging it onto that section's tab list.
  Dropping it on the content of a section splits that section instead: the half
  under the pointer becomes a new section that holds the dragged tab, and the
  other half keeps the section that was there.
- A section whose last tab is moved away disappears, and a list that is left
  with a single section collapses into it.

The layout is stored per game as `user-layout.json` in the user's application
data and written when the window closes.

## Reloading

Source changes are not picked up automatically. Project > Reload rebuilds the
solution with the current main project and loads it again. Asset file changes
are watched and refresh the file browser and the asset index on their own.

## Scene preview

The preview draws the prefab with the transform composition from
`NGame.Contracts`, the same one the engine renders with. It is a software 2D
preview, not the game's renderer: it shows sprites and tile maps, applies the
camera of the scene, and supports panning with W, A, S and D. It reads the
built-in renderers by their discriminator and their property names, so a
renderer from a plugin is not previewed yet.