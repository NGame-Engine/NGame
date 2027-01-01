using System.Text.Json.Serialization;
using NGame.Engine;

namespace NGame.DefaultComponents;



[JsonSerializable(typeof(Transform))]
[JsonSerializable(typeof(AudioListener))]
[JsonSerializable(typeof(AudioSource))]
[JsonSerializable(typeof(Camera))]
[JsonSerializable(typeof(RenderLayer))]
[JsonSerializable(typeof(SpriteRenderer))]
[JsonSerializable(typeof(TileMapRenderer))]
internal partial class DefaultComponentContext : JsonSerializerContext;
