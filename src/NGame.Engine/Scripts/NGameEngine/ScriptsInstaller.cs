using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Scripts;
using NGame.Scripts.NGameEngine;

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
		builder.Services.AddSingleton<ScriptPluginFactory>();

		builder.Services.AddScoped<EntityAccessor>();

		builder.Services.AddScoped(sp =>
			sp.GetRequiredService<EntityAccessor>().GetRequiredEntity());

		builder.Services.AddScoped<ScriptPlugin>();
		builder.Services.AddScoped<IEntityAccess, EntityAccess>();
		builder.Services.AddScoped<IComponentAccess, ComponentAccess>();


		return builder;
	}
}
