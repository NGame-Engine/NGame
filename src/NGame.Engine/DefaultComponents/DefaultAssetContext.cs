using System.Text.Json.Serialization;
using NGame.Engine;

namespace NGame.DefaultComponents;



[JsonSerializable(typeof(AudioClip))]
[JsonSerializable(typeof(Texture))]
[JsonSerializable(typeof(TextureAtlas))]
[JsonSerializable(typeof(Palette))]
internal partial class DefaultAssetContext : JsonSerializerContext;
