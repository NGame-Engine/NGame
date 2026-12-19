using AwesomeAssertions;
using NGame.Editor.Core.Assets;

namespace NGame.Editor.Core.Tests.Assets;



public class AssetDocumentTests
{
	[Fact]
	public void SavesEditsAndKeepsUnknownProperties()
	{
		using var project = new TempProject();
		var path = project.Write(
			"Sample.ng.json",
			"""
			{
			  "$asset": "Test.SampleAsset",
			  "Id": "11111111-1111-1111-1111-111111111111",
			  "Name": "before",
			  "SomethingTheEditorDoesNotKnow": [1, 2, 3]
			}
			"""
		);

		var file = new AssetFile(path, Guid.NewGuid(), "Test.SampleAsset", null);
		var document = AssetDocument.Open(file).SuccessValue!;

		document.Root["Name"] = "after";
		document.MarkChanged();

		document.IsDirty.Should().BeTrue();
		document.Save().HasError.Should().BeFalse();
		document.IsDirty.Should().BeFalse();

		var saved = File.ReadAllText(path);
		saved.Should().Contain("\"after\"");
		saved.Should().Contain("SomethingTheEditorDoesNotKnow");
	}


	[Fact]
	public void ReportsAnErrorForAMissingFile()
	{
		var file = new AssetFile(
			Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.ng.json"),
			Guid.NewGuid(),
			"Test.SampleAsset",
			null
		);

		AssetDocument.Open(file).HasError.Should().BeTrue();
	}
}
