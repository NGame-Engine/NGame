using System.Drawing;
using NGameEditor.Bridge.Files;
using NGameEditor.Bridge.Results;
using NGameEditor.Bridge.Scenes;
using NGameEditor.Bridge.Shared;
using NGameEditor.Bridge.UserInterface;

namespace NGameEditor.Bridge;



public interface IBackendApi
{
	Result SaveCurrentScene();

	Result<EntityDescription> AddEntity(Guid? parentEntityId);
	Result RemoveEntity(Guid entityId);
	Result SetEntityName(Guid entityId, string newName);


	Result<ComponentDescription> AddComponent(
		Guid entityId,
		ComponentTypeDefinition componentTypeDefinition
	);


	Result<UiElementDto> GetEditorForAsset(CompatibleAbsolutePath filePath);
	Result<UiElementDto> GetEditorForEntity(Guid entityId);
	Result UpdateEditorValue(Guid uiElementId, string? serializedNewValue);

	Result<List<AssetDescription>> GetAssetsOfType(AssetTypeDefinition assetTypeDefinition);

	Result SetUpSceneRendering(string memoryFilePath, Size frameSize);
	Result RenderSceneToSharedMemory(CameraData cameraData);
}
