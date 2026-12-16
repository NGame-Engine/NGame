using NGame.Assets;
using NGame.Ecs;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.Texts;



public class TextSystem(
	IAssetProvider assetProvider,
	TextApi textApi
)
	: IComponentChangeListener<FontRenderer>
{
	public void Add(Entity entity, FontRenderer component)
	{
		var fontBytes =
			component.Font != null
				? assetProvider.GetData(component.Font.Id)
				: null;

		textApi.Add(entity, fontBytes, component.Size);
	}


	public void Remove(Entity entity, FontRenderer component) =>
		textApi.Remove(entity);


	public void Draw() => textApi.DrawTexts();
}
