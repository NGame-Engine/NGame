using System.Drawing;
using NGameEditor.Backend.Files;
using NGameEditor.Backend.Scenes;
using NGameEditor.Backend.UserInterface;
using NGameEditor.Bridge;
using NGameEditor.Bridge.Files;
using NGameEditor.Bridge.Results;
using NGameEditor.Bridge.Scenes;
using NGameEditor.Bridge.Shared;
using NGameEditor.Bridge.UserInterface;

namespace NGameEditor.Backend.InterProcessCommunication;



public class BackendApi(
	ISceneSaver sceneSaver,
	ICustomEditorListener customEditorListener,
	IAssetController assetController,
	IEntityController entityController,
	IComponentController componentController,
	ISceneRenderer sceneRenderer
)
	: IBackendApi
{
	public Result SaveCurrentScene() => Result.Try(sceneSaver.SaveCurrentScene);


	public Result<EntityDescription> AddEntity(Guid? parentEntityId) =>
		Result.Try(() => entityController.AddEntity(parentEntityId));


	public Result RemoveEntity(Guid entityId) =>
		Result.Try(() => entityController.RemoveEntity(entityId));


	public Result SetEntityName(Guid entityId, string newName) =>
		Result.Try(() => entityController.SetEntityName(entityId, newName));


	public Result<ComponentDescription> AddComponent(
		Guid entityId,
		ComponentTypeDefinition componentTypeDefinition
	) =>
		Result.Try(() => componentController.AddComponent(entityId, componentTypeDefinition));


	public Result<UiElementDto> GetEditorForAsset(CompatibleAbsolutePath filePath) =>
		Result.Try(() => customEditorListener.GetEditorForFile(filePath.ToAbsoluteFilePath()));


	public Result<UiElementDto> GetEditorForEntity(Guid entityId) =>
		Result.Try(() => customEditorListener.GetEditorForEntity(entityId));


	public Result UpdateEditorValue(Guid uiElementId, string? serializedNewValue) =>
		Result.Try(() => customEditorListener.UpdateEditorValue(uiElementId, serializedNewValue));


	public Result<List<AssetDescription>> GetAssetsOfType(AssetTypeDefinition assetTypeDefinition) =>
		Result.Try(() => assetController.GetAssetsOfType(assetTypeDefinition));


	public Result SetUpSceneRendering(string memoryFilePath, Size frameSize) =>
		Result.Try(() => sceneRenderer.SetUpSceneRendering(memoryFilePath, frameSize));


	public Result RenderSceneToSharedMemory(CameraData cameraData) =>
		Result.Try(() => sceneRenderer.RenderSceneToSharedMemory(cameraData));
}
