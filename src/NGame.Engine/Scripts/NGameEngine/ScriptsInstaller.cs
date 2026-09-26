using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Scripts;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public static class ScriptsInstaller
{
	public static IHostApplicationBuilder AddScripts(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddSingleton(typeof(IScriptSystem<>), typeof(ScriptSystem<>));

		return builder;
	}



	extension(IHost app)
	{
		public IHost UseScripts<TScript>(
			Func<object, string> serialize,
			Func<JsonNode, object?> deserialize
		)
			where TScript : Script =>
			app
				.UseComponentSerializer<TScript>(serialize, deserialize)
				.UseComponentListener<IScriptSystem<TScript>, TScript>()
				.UseUpdateable<IScriptSystem<TScript>>();


		[RequiresUnreferencedCode(
			"Default JSON serializer is not supported in trimming mode.")]
		[RequiresDynamicCode(
			"Default JSON serializer is not supported in trimming mode.")]
		public IHost UseScripts<TScript>()
			where TScript : Script =>
			app
				.UseScripts<TScript>(
					script => JsonSerializer.Serialize(script),
					node => node.Deserialize<TScript>()
				);


		public IHost UseScripts<TScript>(
			JsonTypeInfo<TScript> typeInfo
		)
			where TScript : Script =>
			app
				.UseScripts<TScript>(
					script => JsonSerializer.Serialize(script, typeInfo),
					node => node.Deserialize(typeInfo)
				);
	}
}
