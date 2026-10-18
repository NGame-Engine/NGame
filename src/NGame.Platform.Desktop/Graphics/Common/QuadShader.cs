using System.Text;
using NGame.Assets;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;

namespace NGame.Platform.Desktop.Graphics.Common;



public class QuadShader(uint programId, int projectionLocation)
{
	public uint ProgramId { get; } = programId;
	public int ProjectionLocation { get; } = projectionLocation;
}



public class QuadShaderFactory(
	IGraphicsApi graphicsApi,
	IAssetProvider assetProvider
) : IFactory<QuadShader>
{
	public QuadShader Create()
	{
		var vertexAssetId = Guid.Parse("b16c5edc-1afe-4a4e-9cfd-ebc58c4da8f9");
		var vertexSourceBytes = assetProvider.GetData(vertexAssetId);
		var vertexSource = Encoding.UTF8.GetString(vertexSourceBytes);

		var fragmentAssetId = Guid.Parse("8fd0501b-824c-4bac-b185-b5ae56c8e698");
		var fragmentSourceBytes = assetProvider.GetData(fragmentAssetId);
		var fragmentSource = Encoding.UTF8.GetString(fragmentSourceBytes);

		uint programId = graphicsApi.CompileShader(vertexSource, fragmentSource);

		var projectionLocation =
			graphicsApi.GetUniformLocation(programId, "uProjection");

		return new QuadShader(programId, projectionLocation);
	}
}
