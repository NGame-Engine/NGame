using System.Text;
using AwesomeAssertions;
using NGame.Assets;

namespace NGame.Engine.Tests.Assets;



public class AssetReferenceScannerTests
{
	[Fact]
	public void Scan_ReferenceObject_ReturnsDiscriminatorAndId()
	{
		// Arrange
		var id = Guid.NewGuid();
		var json = $$"""
			{ "Texture": { "$asset": "NGame.Engine.Texture", "Id": "{{id}}" } }
			""";

		// Act
		var references = AssetReferenceScanner.Scan(Encoding.UTF8.GetBytes(json));

		// Assert
		references.Should().ContainSingle();
		references[0].Discriminator.Should().Be("NGame.Engine.Texture");
		references[0].Id.Should().Be(id);
	}


	[Fact]
	public void Scan_IdWithoutDiscriminator_IsIgnored()
	{
		// Arrange
		var json = $$"""
			{ "Id": "{{Guid.NewGuid()}}", "Name": "Entity" }
			""";

		// Act
		var references = AssetReferenceScanner.Scan(Encoding.UTF8.GetBytes(json));

		// Assert
		references.Should().BeEmpty();
	}


	[Fact]
	public void Scan_NestedAndArrayReferences_DeduplicatesRepeatedReferences()
	{
		// Arrange
		var firstId = Guid.NewGuid();
		var secondId = Guid.NewGuid();
		var json = $$"""
			{
				"Components": [
					{ "Texture": { "$asset": "Tex", "Id": "{{firstId}}" } },
					{ "Other": { "$asset": "Tex", "Id": "{{secondId}}" } },
					{ "Nested": { "Inner": { "$asset": "Tex", "Id": "{{firstId}}" } } }
				]
			}
			""";

		// Act
		var references = AssetReferenceScanner.Scan(Encoding.UTF8.GetBytes(json));

		// Assert
		references.Should().HaveCount(2);
		references.Select(x => x.Id).Should().BeEquivalentTo([firstId, secondId]);
	}


	[Fact]
	public void Scan_RootAssetHeader_IsNotAReference()
	{
		// Arrange
		var json = $$"""
			{
				"$asset": "NGame.Engine.Prefab",
				"Id": "{{Guid.NewGuid()}}",
				"Name": "Test Scene",
				"Children": []
			}
			""";

		// Act
		var references = AssetReferenceScanner.Scan(Encoding.UTF8.GetBytes(json));

		// Assert
		references.Should().BeEmpty();
	}


	[Fact]
	public void Scan_RootAssetHeaderWithNestedReference_ReturnsOnlyNested()
	{
		// Arrange
		var prefabId = Guid.NewGuid();
		var textureId = Guid.NewGuid();
		var json = $$"""
			{
				"$asset": "NGame.Engine.Prefab",
				"Id": "{{prefabId}}",
				"Components": [
					{ "Texture": { "$asset": "NGame.Engine.Texture", "Id": "{{textureId}}" } }
				]
			}
			""";

		// Act
		var references = AssetReferenceScanner.Scan(Encoding.UTF8.GetBytes(json));

		// Assert
		references.Should().ContainSingle();
		references[0].Discriminator.Should().Be("NGame.Engine.Texture");
		references[0].Id.Should().Be(textureId);
	}
}
