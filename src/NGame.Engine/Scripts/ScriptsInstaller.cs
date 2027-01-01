using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Scripts.NGameEngine;

namespace NGame.Scripts;



public static class ScriptsInstaller
{
	public static IHostApplicationBuilder AddScripts(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddSingleton(typeof(IScriptSystem<>), typeof(ScriptSystem<>));
		builder.Services.AddSingleton<ScriptPluginFactory>();

		builder.Services.AddScoped<EntityAccessor>();

		builder.Services.AddScoped(
			typeof(Entity),
			sp => sp.GetRequiredService<EntityAccessor>().GetRequiredEntity()
		);

		builder.Services.AddScoped<ScriptPlugin>();
		builder.Services.AddScoped<IEntityAccess, EntityAccess>();
		builder.Services.AddScoped<IComponentAccess, ComponentAccess>();


		return builder;
	}
}
