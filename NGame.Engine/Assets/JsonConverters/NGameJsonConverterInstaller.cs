using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace NGame.Assets.JsonConverters;



public static class NGameJsonConverterInstaller
{
	public static IHostApplicationBuilder AddDefaultJsonConverters(this IHostApplicationBuilder builder)
	{
		builder.Services.AddTransient<JsonConverter, TimeSpanJsonConverter>();

		builder.Services.AddTransient<JsonConverter, Vector2JsonConverter>();
		builder.Services.AddTransient<JsonConverter, Vector3JsonConverter>();
		builder.Services.AddTransient<JsonConverter, QuaternionJsonConverter>();

		builder.Services.AddTransient<JsonConverter, IntVector2JsonConverter>();
		builder.Services.AddTransient<JsonConverter, IntVector3JsonConverter>();
		builder.Services.AddTransient<JsonConverter, IntVector4JsonConverter>();

		return builder;
	}
}
