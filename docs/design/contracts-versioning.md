# NGame.Contracts versioning

This document describes how `NGame.Contracts` is versioned, and what a tool such
as the editor may conclude from a version number. It is written for people using
NGame, not for people working on the engine's internals.

## What Contracts is

`NGame.Contracts` holds the part of the engine that a game and a tool both need
to agree on:

- the base types a game extends, `Asset` and `INGameScript`, and the `Asset` and
  `Component` attributes that mark a type as one
- the conventions that describe a `.ng.json` file: the property names, the
  discriminator strings, and the file suffixes
- the transform composition a game and a preview both compute
- `INGameSerializationContribution`, the interface through which an assembly
  hands over the JSON converters and metadata it needs

A tool depends on Contracts and on nothing else from NGame. That is what lets one
tool build read a game that was compiled against a different engine version.

## Semantic versioning

Contract versions follow semantic versioning from the first release on. Before
that, versions are placeholders.

| Change | Bump |
| --- | --- |
| Add an attribute member, a convention constant, or a new type | minor |
| Fix a bug without changing any type, member, or constant value | patch |
| Rename an attribute, remove a type, change the number or order of members | major |
| Change the value of a convention constant, keeping its name | major |

The last row is the one that surprises people. Renaming a constant breaks the
build of every game that used it, so it is visibly a major change. Editing the
*value* of a constant keeps every caller compiling while changing what ends up on
disk: every `.ng.json` written before the change names a discriminator or a
property that the new build no longer reads. No compiler, analyzer, or test can
catch that, so the bump has to be a deliberate decision by whoever makes the
change.

## Compatibility is directional

A game records the Contracts version it was compiled against. Compare that
version, `g`, with the version the tool itself was compiled against, `e`:

| Condition | Meaning | Result |
| --- | --- | --- |
| `e.major == 0`, or `g.major == 0` | no compatibility promise exists yet | supported |
| `g.major != e.major` | one side speaks an API the other replaced | unsupported |
| `g.major == e.major`, `g.minor <= e.minor` | the tool offers everything the game was written for | supported |
| `g.major == e.major`, `g.minor > e.minor` | the game uses additions the tool does not have | unsupported |

The patch version is never compared, because semantic versioning gives it no API
meaning in either direction.

The first row is what keeps development workable. Semantic versioning says
nothing about a `0.x` version — anything may change at any time — so no
conclusion can be drawn from one and the editor draws none. It also means the
check does not fire while a game and a tool built from different local builds
carry placeholder versions such as `0.0.1`. From `1.0.0` on, both sides carry a
promise and the remaining rows decide.

"Directional" is the point of the table. A newer tool reading an older game is
the normal case and needs no mention. An older tool reading a newer game must
refuse, and that is the case people actually reach by keeping a stale tool
installed next to a game they keep updating.

A concrete example: a tool built against Contracts 1.4 opens a game built
against 1.2 without comment. The same tool refuses a game built against 1.5,
because that game may call a member that was added in 1.5 and the tool has no
implementation for it. A tool built against 2.0 refuses a game built against 1.9
and the other way round, because a major bump replaced the API.

## Why the tool checks, and the runtime does not

The editor loads a game's assemblies into a collectible
`AssemblyLoadContext`, and that context hands the game this editor's own
Contracts assembly whatever version the game asked for. Assembly binding resolves
by simple name once an assembly is loaded, so nothing in the runtime rejects the
mismatch. The game simply binds to the wrong copy, and the first use of a member
that is not there fails somewhere deep — a missing type during a scan, a
`MissingMethodException` while reading an attribute.

The editor therefore reads the Contracts version out of the game's assembly
references, compares it with its own, and refuses before it touches any type. The
message names the assembly that asked, the version the game was built against,
and the version the editor has.

The check lives in `Editor/NGame.Editor.Core/Projects/ContractsCompatibility.cs`,
and it runs while the editor is opening the game, so a refusal costs one build
and no partial state.

## What this does not cover

- **JSON formats contributed by a game or a plugin.** Those come from
  `INGameSerializationContribution` implementations inside the game's own
  assemblies, not from Contracts, so no version of Contracts describes them. The
  editor composes whatever the loaded assemblies hand it.
- **Engine versions.** A game can be built against a newer `NGame.Engine` than
  the editor was built against as long as both use a compatible Contracts. Game
  and editor each load their own engine assembly, and they agree on the Contracts
  types they pass between them.
- **File contents written before a major bump.** A refusal is about the code the
  game contains. Renaming a discriminator also moves the files, and that
  migration is the game's problem, not a version check's.
- **Prerelease versions.** While either side is at major version 0, every
  combination of game and tool reports as supported, which is what you want
  during development.