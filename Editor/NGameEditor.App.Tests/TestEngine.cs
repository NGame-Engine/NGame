using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Engine;

namespace NGameEditor.App.Tests;



internal static class TestEngine
{
	public static JsonSerializerOptions JsonOptions { get; } = Create();


	private static JsonSerializerOptions Create()
	{
		var builder = Host.CreateApplicationBuilder();
		builder.AddNGame();

		using var host = builder.Build();

		return host.Services
			.GetRequiredService<INGameJsonSerializerOptions>()
			.AssetOptions;
	}
}
