---
name: "NGame Engine"
description: "A game engine utilizing the .NET ecosystem"
category: "Game Engine"
author: "Raphael Schmitz"
authorUrl: "https://codeberg.org/raphaelschmitz"
tags: ["game", "engine", "dotnet"]
lastUpdated: "2026-12-19"
---

# NGame Engine

## Project Overview

NGame is a set of .NET libraries that help with creating games.  
It has mainly 2 focuses: Making use of the existing .NET ecosystem, and allowing users  
to extend the engine without needing to access to this codebase.


## Game Project Layout

One game is not necessarily one project. Users are expected to split a game into
several projects in one solution:

- `MyGame.Common` holds the code and assets that every part of the game needs,
  and references `NGame.Engine`.
- `MyGame.Act1`, `MyGame.Act2` and `MyGame.Act3` hold content that is only
  loaded at a time, and reference `MyGame.Common`.
- `MyGame` references the act projects and holds what is common to all
  platforms.
- Every platform gets its own head project: `MyGame.Desktop` references
  `MyGame.Common` and `NGame.Platform.Desktop`, `MyGame.Android` references
  `MyGame.Common` and `NGame.Platform.Android`.

A platform head exists because a platform is delivered as its own package, not
because the game needs different code. Several heads mean several outputs, which
one project cannot provide.

So engine and tooling features must not assume a single project, a single
assembly, or a single output directory. Several projects can each contribute
assets, asset and component types, and JSON serialization metadata. Anything that
walks a game — a build, the asset pipeline, the editor — starts from the solution
and follows project references.

A single project stays valid and stays the smallest thing a user can write.
`Demo.Core` and the `Demo.Desktop`/`Demo.Android` heads show the split, with each
platform head referencing the core project. Never require the split, only support
it.


## Tech Stack

- **Logging**: Microsoft.Extensions.Logging
- **Configuration**: Microsoft.Extensions.Configuration
- **Dependency Injection**: Microsoft.Extensions.DependencyInjection
- **Testing**: xUnit/NSubstitute/AwesomeAssertions
- **Desktop Platform**: Silk.NET.OpenGL/Silk.Net.Windowing


## Development Guidelines

### Formatting
`dotnet format` (which uses .editorconfig) is the gold standard.  
However, it doesn't recognize code generation for configuration,  
so diagnostics IL2026 and IL305 need to be ignored.  
Run `dotnet format --exclude-diagnostics IL2026 IL3050` after you made changes.

### Use comments sparingly  
Only add comments if code does not use the obvious route, to explain why.  
When commenting code, do not add information about how code elsewhere works  
(because that can change, making the comment wrong).

This section does not apply to doc comments, which explain the engine to the
people who write games with it — but only there. Add a doc comment in
`NGame.Contracts`, `NGame.Engine` and `NGame.Platform.*`, on the types and
members a game author calls or derives from. Being `public` is not the
qualifier: a public type in `NGame.Tooling`, in the editor, in a source generator
or in a test project is internal to this repository, so it gets a doc comment
only when this repository needs the explanation. A doc comment describes what
the type or member is and what a game author can do with it — not how it is
implemented internally. Do not reference internal architecture or terms coined
in design discussions (for example layer names) that a first-time user would
not know.

### No backward-compatibility requirement
NGame is not released and has no downstream users yet. Public API can be
changed, renamed, or removed freely when a better design surfaces. Do not keep
obsolete contracts, compatibility shims, or deprecated overloads for their own
sake — prefer the cleaner API.

### Versioning
NGame follows semantic versioning from the first release on. Until then, version
numbers are placeholders and nothing depends on them.

`NGame.Contracts` is the assembly a game and a tool share, so its version is
also a promise about what a tool can read:

- **Major**: the API a game compiles against changed. Renaming or removing a
  type, an attribute member, or a convention constant is a major change.
- **Minor**: API was added. A game built against an older minor keeps working
  with anything newer in the same major.
- **Patch**: nothing an API consumer can observe changed, including constant
  values.

The value of a convention constant is part of the contract even though the symbol
stays. Changing `TransformConventions.Discriminator`, a key of
`PrefabConventions`, or a property name in `AssetConventions` invalidates the
`.ng.json` files that already exist in the field, so it is a major change just
like removing the constant would be. No build catches this, so deciding the bump
is the author's job.

`AssemblyVersion` has to follow the package version, which the SDK does by
default as long as no project overrides it. A tool that loads a game reads the
Contracts version the game was compiled against from the game's assembly
references, so a constant `AssemblyVersion` would make that check stop working
without failing.

The rule a tool applies is directional: a game is supported when
`game.major == tool.major && game.minor <= tool.minor`. Patch versions are not
compared, because they carry no API meaning. No rule applies while either side
is still at major version 0, since semantic versioning promises nothing there.
The reasoning, and what the editor does when a game is not supported, is written
down in `docs/design/contracts-versioning.md`.


## Environment Setup

### Development Requirements

- .NET SDK: 10


## Performance Optimization

### Performance vs ease-of-use
Follow a 2-layer approach. The two layers pull in opposite directions; they are
not a difficulty ladder. One is as performant as reasonably possible, the other
is as easy as possible and sacrifices performance for that.

An example is the `NGame.Engine.Script` component:
The `Script` base class, provides less performant helper methods.
An advanced user would create ECS components and systems.

Another example is type registration:

- Easy layer: `app.UseNGameTypesInThisAssembly()` scans the assembly at runtime
  and registers every asset, component and script it finds. Single types are
  registered with `UseAsset<T>()`, `UseComponent<T>()` and `UseScripts<T>()`.
  No declarations, no setup.
- Performance layer: declare the type in a `JsonSerializerContext`
  (`[JsonSerializable]`) and derive it from `Asset`/`Script` or give it
  `[Component]`. The `NGame.Engine.SourceGeneration` generator turns those
  declarations into explicit registration code for that assembly; every host
  calls `UseAOTNGameTypesInThisAssembly()`, and a plugin exposes that call from
  its own `Use...` method. Survives trimming and native AOT.

The easy layer must not inherit requirements from the performance layer. That is
why the reflection resolver is added automatically when
`JsonSerializer.IsReflectionEnabledByDefault` is true: a normal build gets it for
free, an AOT build never does. The `[RequiresUnreferencedCode]` and
`[RequiresDynamicCode]` warnings on the easy layer are the correct signal for an
application that enabled AOT, not a reason to drop that layer. Registering the
same type through both layers throws, so a type belongs to exactly one of them.

This also means _we_ have to register every type explicitly in the engine.

The AOT requirement applies to the libraries a game consumes, because a game
can only be published AOT when everything it references is AOT-compatible. The
editor and the other tools in this repository are separate applications and
never become part of a game's output, so their own AOT compatibility does not
matter and must not drive design decisions there.

### Do not optimize for the demo project
There is a demo at `src/Demo.Core/` and `src/Demo.Desktop/`,
but this is only for verifying if it works correctly.
Do no optimize for how things are set up in this demo project,
but for how users of the engine could use it for their projects.
