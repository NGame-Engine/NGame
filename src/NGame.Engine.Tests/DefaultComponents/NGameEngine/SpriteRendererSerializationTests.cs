using System.Drawing;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Microsoft.Extensions.Hosting;
using NGame.DefaultComponents;

namespace NGame.Engine.Tests.DefaultComponents.NGameEngine;



public class SpriteRendererSerializationTests
{
	public SpriteRendererSerializationTests()
	{
		var builder = Host.CreateApplicationBuilder();
		builder.AddAssets();

		_host = builder.Build();

		// Building DefaultComponentContext's type info calls
		// AssetJsonConverter.CanConvert for the Texture property, which dereferences
		// the static AssetJsonConverter.Implementation. UseAssets() assigns it.
		_host
			.UseAssets()
			.UseAssetType<Texture>(DefaultAssetContext.Default.Texture);
	}


	private readonly IHost _host;


	[Fact]
	public void RoundTrip_ValueMembers_ArePreserved()
	{
		// Texture stays null: AssetJsonConverterImplementation.Read resolves an asset
		// reference through IAssetProvider, so a populated one needs a real asset
		// storage. That plumbing is unrelated to SpriteRenderer's layout.
		var spriteRenderer = new SpriteRenderer
		{
			Color = Color.Crimson,
			Offset = new Vector2(0.25f, 0.75f),
			SpriteName = "topleft"
		};

		var typeInfo = DefaultComponentContext.Default.SpriteRenderer;

		var json = JsonSerializer.Serialize(spriteRenderer, typeInfo);
		var result = JsonNode.Parse(json)!.Deserialize(typeInfo);

		// Color.Equals also compares the known-colour index, so a reconstructed
		// ARGB colour never equals a named one. ARGB is what ToVector4 reads.
		result.Color.ToArgb().Should().Be(spriteRenderer.Color.ToArgb());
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

		var result = json.Deserialize(DefaultComponentContext.Default.SpriteRenderer);

		result.Color.Should().Be(Color.White);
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

		defaulted.Color.Should().NotBe(Color.White);
		defaulted.Offset.Should().Be(Vector2.Zero);
		defaulted.SpriteName.Should().BeNull();

		initialized.Color.Should().Be(Color.White);
		initialized.Offset.Should().Be(new Vector2(0.5f, 0.5f));
		initialized.SpriteName.Should().Be("");
	}
}
