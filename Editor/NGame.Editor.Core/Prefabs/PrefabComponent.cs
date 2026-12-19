using System.Text.Json.Nodes;

namespace NGame.Editor.Core.Prefabs;



public sealed record PrefabComponent(
	JsonObject Node,
	string Discriminator,
	bool IsRecognized
);
