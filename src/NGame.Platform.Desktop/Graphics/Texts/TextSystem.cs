using NGame.Assets;
using NGame.Ecs;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.Texts;



internal class TextSystem(
	IAssetProvider assetProvider,
	TextApi textApi
)
	: IComponentChangeListener<FontRenderer>
{
	public void Add(Guid entityId, FontRenderer component)
	{
		var fontBytes =
			component.Font != null
				? assetProvider.GetData(component.Font.Id)
				: null;

		textApi.Add(entityId, fontBytes, component.Size);
	}


	public void Remove(Guid entityId, FontRenderer component) =>
		textApi.Remove(entityId);


	public void Draw() => textApi.DrawTexts();
}
