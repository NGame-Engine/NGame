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
}
