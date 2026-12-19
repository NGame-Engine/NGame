using AwesomeAssertions;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Prefabs;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.Core.Tests.Prefabs;



public class PrefabDocumentTests
{
	private static PrefabDocument CreateDocument(TempProject project)
	{
		var path = project.Write(
			"Scene.ng.json",
			"""
			{
			  "$asset": "NGame.Engine.Prefab",
			  "Id": "9887B030-0E28-48CD-B84C-D4887951D088",
			  "Name": "Test Scene",
			  "Children": [
			    {
			      "Id": "19EE72AC-68AD-491E-B40A-BDA3E2287168",
			      "Name": "Camera",
			      "Components": [ { "$type": "Test.SampleComponent", "Enabled": true } ]
			    }
			  ]
			}
			"""
		);

		var file = new AssetFile(path, Guid.NewGuid(), "NGame.Engine.Prefab", null);
		var document = AssetDocument.Open(file).SuccessValue!;
		var types = ProjectTypeScanner.Scan([typeof(SampleComponent).Assembly]);

		return new PrefabDocument(document, types, TestEngine.JsonOptions);
	}


	[Fact]
	public void ReadsTheEntityTree()
	{
		using var project = new TempProject();
		var document = CreateDocument(project);

		document.Name.Should().Be("Test Scene");
		document.Id.Should().Be(Guid.Parse("9887B030-0E28-48CD-B84C-D4887951D088"));

		var entity = document.Entities.Should().ContainSingle().Subject;
		entity.Name.Should().Be("Camera");
		entity.Components.Should().ContainSingle().Which.IsRecognized.Should().BeTrue();
	}


	[Fact]
	public void AddsAndRemovesEntities()
	{
		using var project = new TempProject();
		var document = CreateDocument(project);

		var parent = document.AddEntity(null, "Parent");
		var child = parent.AddChild("Child");

		document.Entities.Should().HaveCount(2);
		document.Entities[1].Children.Should().ContainSingle().Which.Name.Should().Be("Child");

		child.Remove();
		document.Entities[1].Children.Should().BeEmpty();

		parent.Remove();
		document.Entities.Should().ContainSingle();
	}


	[Fact]
	public void GivesANewEntityATransform()
	{
		using var project = new TempProject();
		var document = CreateDocument(project);

		var entity = document.AddEntity(null, "New Entity");
		var child = entity.AddChild("New Child");

		entity.Components.Should().ContainSingle()
			.Which.Discriminator.Should().Be("NGame.Engine.Transform");
		child.Components.Should().ContainSingle()
			.Which.Discriminator.Should().Be("NGame.Engine.Transform");
	}


	[Fact]
	public void AddsAComponentWithItsDefaults()
	{
		using var project = new TempProject();
		var document = CreateDocument(project);
		var entity = document.Entities[0];

		var component = entity.AddComponent("Test.SampleComponent");

		component.IsRecognized.Should().BeTrue();
		component.Node["$type"]!.GetValue<string>().Should().Be("Test.SampleComponent");
		component.Node["Numbers"].Should().NotBeNull();
		entity.Components.Should().HaveCount(2);

		entity.RemoveComponent(component);
		entity.Components.Should().ContainSingle();
	}


	[Fact]
	public void KeepsUnrecognizedComponents()
	{
		using var project = new TempProject();
		var document = CreateDocument(project);
		var entity = document.Entities[0];

		var component = entity.AddComponent("Some.Unknown.Component");

		component.IsRecognized.Should().BeFalse();
		component.Node["$type"]!.GetValue<string>().Should().Be("Some.Unknown.Component");
	}


	[Fact]
	public void RaisesStructureChangedForStructuralEditsOnly()
	{
		using var project = new TempProject();
		var document = CreateDocument(project);

		var structureChanges = 0;
		document.StructureChanged += () => structureChanges++;

		document.Entities[0].Name = "renamed";
		structureChanges.Should().Be(0);
		document.Document.IsDirty.Should().BeTrue();

		document.AddEntity(null, "New");
		structureChanges.Should().Be(1);
	}


	[Fact]
	public void SavesTheEditedTree()
	{
		using var project = new TempProject();
		var document = CreateDocument(project);

		document.AddEntity(null, "New Entity");
		document.Document.Save().HasError.Should().BeFalse();

		var saved = File.ReadAllText(document.Document.Source.FilePath);
		saved.Should().Contain("New Entity");
		saved.Should().Contain("Test.SampleComponent");
	}
}
