# NGame Engine

Description TBD

## Registering asset and component types

The engine serializes assets, components and scripts through `System.Text.Json`,
so it has to know which types exist. There are two layers for that, and they
pull in opposite directions: pick the one that matches your project.

### Easy layer: reflection

One call per assembly finds every asset, component and script type:

```csharp
app
    .UseNGame()
    .UseNGameTypesInThisAssembly();
```

Single types can be registered one at a time:

```csharp
app.UseAsset<MyTexture>();
app.UseComponent<MyHealth>();
app.UseScripts<MyCameraMover>();
```

No declarations and no setup. The methods are marked
`[RequiresUnreferencedCode]` and `[RequiresDynamicCode]`, so a project that
enables trimming or native AOT is warned at the call site. The reflection-based
JSON resolver is added automatically whenever the runtime allows reflection, so
nothing has to be configured for it.

Registering the same type twice throws, including registering it through both
layers.

### Performance layer: declarations

Declare the type in a `JsonSerializerContext` of its assembly:

```csharp
using System.Text.Json.Serialization;

namespace MyGame;

[JsonSerializable(typeof(Health))]
[JsonSerializable(typeof(MyTexture))]
internal partial class GameJsonContext : JsonSerializerContext;
```

Derive the type from `Asset` or `Script`, or annotate it with `[Component]`.
`[Asset]` and `[Component]` may also carry a `Name` and a `Discriminator`.

Register the context on the builder and call the generated entry point once,
after `UseNGame()`:

```csharp
builder.AddNGame().AddJsonContext(GameJsonContext.Default);

using var app = builder.Build();

app
    .UseNGame()
    .UseAOTNGameTypesInThisAssembly();
```

The generator emits an internal `NGameRegistration` class into every assembly
that declares registrable types. It contains the explicit registration the
engine needs for trimming and native AOT: one entry per asset, component and
script type, with the discriminator taken from the attribute. Because the class
is internal, a game, the engine and every plugin each have their own; a plugin
calls `UseAOTNGameTypesInThisAssembly()` from its own `Use...` method, so a game
only ever calls its own.