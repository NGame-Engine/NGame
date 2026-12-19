using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace NGame.Assets.JsonConverters;



public static class NGameJsonConverterInstaller
{
	public static IHostApplicationBuilder AddDefaultJsonConverters(this IHostApplicationBuilder builder)
	{
		foreach (var converter in DefaultJsonConverters.All)
		{
			builder.Services.AddSingleton(converter);
		}

		return builder;
	}
}
