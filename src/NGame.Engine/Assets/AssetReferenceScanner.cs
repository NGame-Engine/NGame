using System.Text.Json;

namespace NGame.Assets;



public readonly record struct AssetReference(string Discriminator, Guid Id);



/// <summary>
/// Collects every <c>{"$asset": "&lt;discriminator&gt;", "Id": "&lt;guid&gt;"}</c>
/// reference embedded in an asset's JSON, so the referenced assets can be
/// loaded before deserialization needs them.
/// </summary>
internal static class AssetReferenceScanner
{
	public static IReadOnlyList<AssetReference> Scan(ReadOnlySpan<byte> utf8Json)
	{
		var result = new List<AssetReference>();
		var seen = new HashSet<AssetReference>();
		var objects = new Stack<PendingObject>();

		var reader = new Utf8JsonReader(utf8Json);
		string? pendingProperty = null;

		while (reader.Read())
		{
			switch (reader.TokenType)
			{
				case JsonTokenType.StartObject:
					objects.Push(new PendingObject());
					pendingProperty = null;
					break;

				case JsonTokenType.EndObject:
					{
						var pendingObject = objects.Pop();

						// The root object declares what the file itself is
						// ("$asset") and is not a reference; only nested objects
						// refer to other assets.
						if (objects.Count > 0 &&
							pendingObject.Discriminator is { } discriminator &&
							pendingObject.Id is { } id)
						{
							var reference = new AssetReference(discriminator, id);
							if (seen.Add(reference)) result.Add(reference);
						}

						pendingProperty = null;
						break;
					}

				case JsonTokenType.PropertyName:
					pendingProperty =
						reader.ValueTextEquals("$asset"u8) ? "$asset" :
						reader.ValueTextEquals("Id"u8) ? "Id" : null;
					break;

				case JsonTokenType.String:
					if (pendingProperty != null && objects.Count > 0)
					{
						var pendingObject = objects.Peek();

						// A reference object carries both properties; either one
						// alone (e.g. a prefab or entity Id) is not a reference.
						if (pendingProperty == "$asset")
						{
							pendingObject.Discriminator = reader.GetString();
						}
						else if (reader.TryGetGuid(out var guid))
						{
							pendingObject.Id = guid;
						}
					}

					pendingProperty = null;
					break;

				default:
					pendingProperty = null;
					break;
			}
		}

		return result;
	}



	private sealed class PendingObject
	{
		public string? Discriminator;
		public Guid? Id;
	}
}
