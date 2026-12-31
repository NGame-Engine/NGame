using System.Text.Json;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;
using NGame.DefaultComponents;
using NGame.Engine;

namespace NGame.Engine.Tests.DefaultComponents.NGameEngine;



public class PaletteSerializationTests
{
	[Fact]
	public void BuiltInDiscriminator_MatchesAttribute()
	{
		AssetAttribute.GetDiscriminator(typeof(Palette))
			.Should().Be(BuiltInDiscriminators.Palette);
	}


	[Fact]
	public void RoundTrip_PreservesColors()
	{
		var palette = new Palette
		{
			Id = Guid.Parse("8C20F6A4-1E8D-4C7B-9A51-2F0D7E6B4A10"),
			Colors =
			[
				new Color32(0xE6, 0x39, 0x46, 0xFF),
				new Color32(0x45, 0x7B, 0x9D, 0xFF),
			],
		};
		var options = new JsonSerializerOptions
		{
			TypeInfoResolver = DefaultAssetContext.Default,
		};
		options.Converters.Add(new Color32JsonConverter());

		var json = JsonSerializer.Serialize(palette, options);
		var result = JsonSerializer.Deserialize<Palette>(json, options);

		json.Should().Contain("#E63946FF");
		result.Should().NotBeNull();
		result!.Id.Should().Be(palette.Id);
		result.Colors.Should().Equal(palette.Colors);
	}
}
