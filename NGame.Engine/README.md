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

app.UseNGame();

MyGame.GeneratedTypes.Use(app);
```

The generator emits `GeneratedTypes` into every assembly that declares
registrable types. It is internal, named after the assembly, and contains the
explicit registration the engine needs for trimming and native AOT. A plugin
calls its own generated entry point from its `Use...` method, so a game only
ever calls its own.