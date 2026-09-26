using System.IO.Compression;
using System.Text.Json.Nodes;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace NGame.Assets.ZipStorages;



internal class TableOfContentsReader(
	IHostEnvironment hostEnvironment
)
{
	public TableOfContents ReadTableOfContents()
	{
		var assetPackFiles =
			hostEnvironment
				.ContentRootFileProvider
				.GetDirectoryContents(AssetConventions.AssetPackSubFolder)
				.Where(x =>
					!x.IsDirectory &&
					x.Name.EndsWith(".ngpack")
				)
				.SelectMany(GetIntermediateAssetEntries)
				.ToDictionary(
					x => x.Id,
					x => new AssetEntry(x.PackName, x.JsonFilePath, x.DataFilePath)
				);

		return new TableOfContents(assetPackFiles);
	}


	private static IEnumerable<IntermediateAssetEntry> GetIntermediateAssetEntries(
		IFileInfo assetPackFilePath
	)
	{
		using var fileStream = assetPackFilePath.CreateReadStream();
		using var zipArchive = new ZipArchive(fileStream, ZipArchiveMode.Read);

		return
			zipArchive
				.Entries
				.Where(x => x.Name.EndsWith(".ng.json"))
				.Select(x =>
					{
						var assetId = GetAssetId(x);

						var dataFileZipEntry =
							zipArchive
								.Entries
								.Select(y => y.FullName)
								.FirstOrDefault(y =>
									$"{y}.ng.json" == x.FullName
								);

						return new IntermediateAssetEntry(
							assetPackFilePath.Name,
							assetId,
							x.FullName,
							dataFileZipEntry
						);
					}
				)
				.ToList();
	}


	private static Guid GetAssetId(ZipArchiveEntry zipArchiveEntry)
	{
		try
		{
			using var zippedFileStream = zipArchiveEntry.Open();
			using var reader = new StreamReader(zippedFileStream);

			var jsonNode = JsonNode.Parse(zippedFileStream)!;
			var idNode = jsonNode["Id"]!;
			var guidString = idNode.GetValue<string>();
			return Guid.Parse(guidString);
		}
		catch (Exception e)
		{
			throw new InvalidOperationException(
				$"Unable to parse asset {zipArchiveEntry}",
				e
			);
		}
	}



	private record IntermediateAssetEntry(
		string PackName,
		Guid Id,
		string JsonFilePath,
		string? DataFilePath
	);
}
