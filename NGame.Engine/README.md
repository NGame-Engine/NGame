# NGame Engine

Description TBD

## Registering asset and component types

A type becomes available to the engine by two declarations:

1. Derive from `Asset` or `Script`, or annotate the type with `[Component]`.
   `[Asset]` and `[Component]` may also carry a `Name` and a `Discriminator`.
2. List the type in a `JsonSerializerContext` of its own assembly:

```csharp
using System.Text.Json.Serialization;

namespace MyGame;

[JsonSerializable(typeof(Health))]
[JsonSerializable(typeof(MyTexture))]
internal partial class GameJsonContext : JsonSerializerContext;
```

Register the context on the builder and call the generated entry point once,
after `UseNGame()`:

```csharp
builder.AddNGame().AddJsonContext(GameJsonContext.Default);

using var app = builder.Build();

app
    .UseNGame()
    .UseNGameTypesInThisAssembly();
```

The generator emits an internal `NGameRegistration` class into every assembly
that declares registrable types. It contains the explicit registration the
engine needs for trimming and native AOT: one entry per asset, component and
script type, with the discriminator taken from the attribute. Because the class
is internal, a game, the engine and every plugin each have their own; a plugin
calls `UseNGameTypesInThisAssembly()` from its own `Use...` method, so a game
only ever calls its own.