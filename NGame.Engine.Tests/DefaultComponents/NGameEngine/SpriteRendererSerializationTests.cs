using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.DefaultComponents;

namespace NGame.Engine.Tests.DefaultComponents.NGameEngine;



[Collection("Setting IAssetJsonConverterImplementation")]
public class SpriteRendererSerializationTests
{
	public SpriteRendererSerializationTests()
	{
		var builder = Host.CreateApplicationBuilder();
		builder
			.AddAssets()
			.AddJsonContext(DefaultAssetContext.Default)
			.AddJsonContext(DefaultComponentContext.Default);

		_host = builder.Build();

		// Building the component type info calls AssetJsonConverter.CanConvert for
		// the TextureAtlas property, which dereferences the static
		// AssetJsonConverter.Implementation. UseAssets() assigns it.
		_host.UseAssets();

		_jsonOptions =
			_host.Services.GetRequiredService<INGameJsonSerializerOptions>();

		_host.UseAssetSerializers(
			new AssetTypeDescriptor[]
			{
				new(
					AssetSerializer.FromJsonTypeInfo(
						_jsonOptions.GetAssetTypeInfo<Texture>()
					),
					typeof(Texture),
					AssetAttribute.GetDiscriminator(typeof(Texture)),
					AssetAttribute.GetName(typeof(Texture))
				)
			}
		);
	}


	private readonly IHost _host;
	private readonly INGameJsonSerializerOptions _jsonOptions;


	[Fact]
	public void RoundTrip_ValueMembers_ArePreserved()
	{
		// Texture stays null: AssetJsonConverterImplementation.Read resolves an asset
		// reference through IAssetProvider, so a populated one needs a real asset
		// storage. That plumbing is unrelated to SpriteRenderer's layout.
		var spriteRenderer = new SpriteRenderer
		{
			Color = new IntVector4(220, 20, 60, 255),
			Offset = new Vector2(0.25f, 0.75f),
			SpriteName = "topleft"
		};

		var typeInfo = _jsonOptions.GetComponentTypeInfo<SpriteRenderer>();

		var json = JsonSerializer.Serialize(spriteRenderer, typeInfo);
		var result = JsonNode.Parse(json)!.Deserialize(typeInfo);

		result.Color.Should().Be(spriteRenderer.Color);
		result.Offset.Should().Be(spriteRenderer.Offset);
		result.SpriteName.Should().Be(spriteRenderer.SpriteName);
		result.TextureAtlas.Should().BeNull();
	}


	[Fact]
	public void Deserialize_MissingMembers_FallsBackToFieldInitializers()
	{
		var json = JsonNode.Parse(
			$$"""
			  {
			    "$type": "{{ComponentAttribute.GetDiscriminator(typeof(SpriteRenderer))}}"
			  }
			  """
		)!;

		var result = json.Deserialize(_jsonOptions.GetComponentTypeInfo<SpriteRenderer>());

		result.Color.Should().Be(new IntVector4(255));
		result.Offset.Should().Be(new Vector2(0.5f, 0.5f));
		result.SpriteName.Should().Be("");
		result.TextureAtlas.Should().BeNull();
	}


	[Fact]
	public void Default_IsNotTheSameAsNew()
	{
		// Field initializers do not run for default(SpriteRenderer), nor for the
		// elements of the component array a chunk allocates. Pinned here because
		// the JSON path above relies on the parameterless constructor instead.
		var defaulted = default(SpriteRenderer);
		var initialized = new SpriteRenderer();

		defaulted.Color.Should().NotBe(new IntVector4(255));
		defaulted.Offset.Should().Be(Vector2.Zero);
		defaulted.SpriteName.Should().BeNull();

		initialized.Color.Should().Be(new IntVector4(255));
		initialized.Offset.Should().Be(new Vector2(0.5f, 0.5f));
		initialized.SpriteName.Should().Be("");
	}
}
