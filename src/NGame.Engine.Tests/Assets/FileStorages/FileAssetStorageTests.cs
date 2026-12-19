using System.Text;
using AwesomeAssertions;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Assets.FileStorages;

namespace NGame.Engine.Tests.Assets.FileStorages;



public class FileAssetStorageTests
{
	[Fact]
	public async Task GetAssetJson_AndGetData_ReturnFileBytes()
	{
		// Arrange
		var root = CreateRoot();
		var withDataId = Guid.NewGuid();
		var withoutDataId = Guid.NewGuid();

		var withDataJson = """{ "Id": "…", "Name": "Grüße" }""";
		var withDataJsonBytes = Encoding.UTF8.GetBytes(withDataJson);
		var withoutDataJsonBytes = "{}"u8.ToArray();
		var dataBytes = new byte[] { 0, 1, 2, 255, 128 };

		try
		{
			WriteFile(
				root,
				"_assetpacks/Test/assetpack.manifest.json",
				Manifest(
					(withDataId, "sprite.png.ng.json", "sprite.png"),
					(withoutDataId, "scene.ng.json", null)
				)
			);
			WriteFile(root, "_assetpacks/Test/sprite.png.ng.json", withDataJson);
			WriteBytes(root, "_assetpacks/Test/sprite.png", dataBytes);
			WriteFile(root, "_assetpacks/Test/scene.ng.json", "{}");

			// A directory without a manifest is not a pack.
			WriteFile(root, "_assetpacks/Stale/leftover.txt", "ignored");

			using var fileProvider = new PhysicalFileProvider(root);
			var hostEnvironment = new TestHostEnvironment(fileProvider);
			var storage = new FileAssetStorage(
				hostEnvironment,
				new PackDirectoryReader(hostEnvironment)
			);

			// Act
			var assetIds = storage.AssetIds;
			var syncJsons = storage.GetAssetJson([withDataId, withoutDataId]);
			var asyncJsons = await storage.GetAssetJsonAsync([withDataId]);
			var syncData = storage.GetData(withDataId);
			var asyncData = await storage.GetDataAsync(withDataId);

			// Assert
			assetIds.Should().BeEquivalentTo(new[] { withDataId, withoutDataId });
			storage.HasAsset(withDataId).Should().BeTrue();
			storage.HasAsset(Guid.NewGuid()).Should().BeFalse();

			syncJsons[withDataId].Should().BeEquivalentTo(withDataJsonBytes);
			syncJsons[withoutDataId].Should().BeEquivalentTo(withoutDataJsonBytes);
			asyncJsons[withDataId].Should().BeEquivalentTo(withDataJsonBytes);

			syncData.Should().BeEquivalentTo(dataBytes);
			asyncData.Should().BeEquivalentTo(dataBytes);
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void ReadTableOfContents_DuplicateIdAcrossPacks_ThrowsNamingBothPacks()
	{
		// Arrange
		var root = CreateRoot();
		var assetId = Guid.NewGuid();

		try
		{
			WriteFile(
				root,
				"_assetpacks/First/assetpack.manifest.json",
				Manifest((assetId, "a.ng.json", null))
			);
			WriteFile(
				root,
				"_assetpacks/Second/assetpack.manifest.json",
				Manifest((assetId, "b.ng.json", null))
			);

			using var fileProvider = new PhysicalFileProvider(root);
			var hostEnvironment = new TestHostEnvironment(fileProvider);
			var reader = new PackDirectoryReader(hostEnvironment);

			// Act
			var readTableOfContents = () => reader.ReadTableOfContents();

			// Assert
			var exception = readTableOfContents
				.Should()
				.Throw<InvalidOperationException>()
				.Which;

			exception.Message.Should().Contain("First").And.Contain("Second");
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void ReadTableOfContents_InvalidManifest_ThrowsNamingThePack()
	{
		// Arrange
		var root = CreateRoot();

		try
		{
			WriteFile(root, "_assetpacks/Broken/assetpack.manifest.json", "not json");

			using var fileProvider = new PhysicalFileProvider(root);
			var hostEnvironment = new TestHostEnvironment(fileProvider);
			var reader = new PackDirectoryReader(hostEnvironment);

			// Act
			var readTableOfContents = () => reader.ReadTableOfContents();

			// Assert
			readTableOfContents
				.Should()
				.Throw<InvalidOperationException>()
				.WithMessage("*Broken*");
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void ReadTableOfContents_EntryPathEscapingPack_Throws()
	{
		// Arrange
		var root = CreateRoot();
		var assetId = Guid.NewGuid();

		try
		{
			WriteFile(
				root,
				"_assetpacks/Test/assetpack.manifest.json",
				Manifest((assetId, "../outside.ng.json", null))
			);

			using var fileProvider = new PhysicalFileProvider(root);
			var hostEnvironment = new TestHostEnvironment(fileProvider);
			var reader = new PackDirectoryReader(hostEnvironment);

			// Act
			var readTableOfContents = () => reader.ReadTableOfContents();

			// Assert
			readTableOfContents
				.Should()
				.Throw<InvalidOperationException>()
				.WithMessage("*invalid entry path*");
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	private static string Manifest(params (Guid Id, string Json, string? Data)[] assets)
	{
		var entries = assets.Select(asset =>
			asset.Data == null
				? $$"""{"id":"{{asset.Id}}","json":"{{asset.Json}}"}"""
				: $$"""{"id":"{{asset.Id}}","json":"{{asset.Json}}","data":"{{asset.Data}}"}"""
		);

		return $$"""{"assets":[{{string.Join(",", entries)}}]}""";
	}


	private static string CreateRoot()
	{
		var root = Path.Combine(Path.GetTempPath(), $"ngame-files-{Guid.NewGuid():N}");
		Directory.CreateDirectory(root);
		return root;
	}


	private static void WriteFile(string root, string relativePath, string content)
	{
		var path = Path.Combine(root, relativePath);
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		File.WriteAllText(path, content);
	}


	private static void WriteBytes(string root, string relativePath, byte[] content)
	{
		var path = Path.Combine(root, relativePath);
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		File.WriteAllBytes(path, content);
	}


	private sealed class TestHostEnvironment(IFileProvider fileProvider) : IHostEnvironment
	{
		public string EnvironmentName { get; set; } = "Test";
		public string ApplicationName { get; set; } = "Test";
		public string ContentRootPath { get; set; } = "";
		public IFileProvider ContentRootFileProvider { get; set; } = fileProvider;
	}
}
