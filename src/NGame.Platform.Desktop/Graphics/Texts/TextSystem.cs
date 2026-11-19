using NGame.Assets;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.Texts;



public class TextSystem(
	IAssetProvider assetProvider,
	IGraphicsApi graphicsApi
	)
	: ISystem<FontRenderer>
{
	public void Add(Entity entity, FontRenderer component)
	{
		var fontBytes =
			component.Font != null
				? assetProvider.GetData(component.Font.Id)
				: null;
		
		graphicsApi.AddText(entity, fontBytes, component.Size);
	}


	public void Remove(Entity entity, FontRenderer component) =>
		graphicsApi.RemoveText(entity);


	public void Update() => graphicsApi.DrawTexts();
}
