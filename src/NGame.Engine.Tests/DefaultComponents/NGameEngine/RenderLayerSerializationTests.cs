using System.Text.Json;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.DefaultComponents;

namespace NGame.Engine.Tests.DefaultComponents.NGameEngine;



public class RenderLayerSerializationTests : IDisposable
{
	public RenderLayerSerializationTests()
	{
		var builder = Host.CreateApplicationBuilder();
		builder
			.AddAssets()
			.AddJsonContext(DefaultAssetContext.Default)
			.AddJsonContext(DefaultComponentContext.Default);

		_host = builder.Build();

		_jsonOptions =
			_host.Services.GetRequiredService<INGameJsonSerializerOptions>();
	}


	private readonly IHost _host;
	private readonly INGameJsonSerializerOptions _jsonOptions;


	[Fact]
	public void RoundTrip_Layer_IsPreserved()
	{
		var renderLayer = new RenderLayer { Layer = -3 };

		var typeInfo = _jsonOptions.GetComponentTypeInfo<RenderLayer>();

		var json = JsonSerializer.Serialize(renderLayer, typeInfo);
		var result = JsonNode.Parse(json)!.Deserialize(typeInfo);

		result.Layer.Should().Be(-3);
	}


	[Fact]
	public void Deserialize_MissingLayer_FallsBackToZero()
	{
		var json = JsonNode.Parse(
			$$"""
			  {
			    "$type": "{{ComponentAttribute.GetDiscriminator(typeof(RenderLayer))}}"
			  }
			  """
		)!;

		var result =
			json.Deserialize(_jsonOptions.GetComponentTypeInfo<RenderLayer>());

		result.Layer.Should().Be(0);
	}


	public void Dispose()
	{
		_host.Dispose();
	}
}
