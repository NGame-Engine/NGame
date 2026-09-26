using System.Text.Json;
using System.Text.Json.Nodes;

namespace NGame.Prefabs.Serializers;



internal interface IJsonMerger
{
	void Merge(JsonObject defaultObject, JsonObject overrideObject);
}



internal class JsonMerger : IJsonMerger
{
	public void Merge(JsonObject defaultObject, JsonObject overrideObject)
	{
		foreach (var (propertyName, defaultNode) in defaultObject)
		{
			if (defaultNode == null) continue;

			if (!overrideObject.ContainsKey(propertyName))
			{
				overrideObject[propertyName] = defaultNode.DeepClone();
				continue;
			}

			var overrideNode = overrideObject[propertyName];
			if (overrideNode == null) continue;

			switch (defaultNode.GetValueKind())
			{
				case JsonValueKind.Object:
					Merge(defaultNode.AsObject(), overrideNode.AsObject());
					break;
				case JsonValueKind.Array:
					MergeArrayItems(defaultNode, overrideNode);
					break;
			}
		}
	}


	private void MergeArrayItems(JsonNode defaultNode, JsonNode overrideNode)
	{
		var defaultArray = defaultNode.AsArray();
		var overrideArray = overrideNode.AsArray();

		for (int i = 0; i < defaultArray.Count; i++)
		{
			if (i >= overrideArray.Count) break;

			var overrideChildNode = overrideArray[i]?.AsObject();

			var defaultChildNode = defaultArray[i]?.AsObject();
			if (defaultChildNode == null) continue;

			if (overrideChildNode == null)
			{
				overrideArray[i] = defaultChildNode.DeepClone();
				continue;
			}

			Merge(defaultChildNode, overrideChildNode);
		}
	}
}
