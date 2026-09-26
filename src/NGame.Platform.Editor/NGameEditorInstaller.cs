using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace NGame.Platform.Editor;



public static class NGameEditorInstaller
{
	public static IHostApplicationBuilder AddNGameEditor(
		this IHostApplicationBuilder builder
	)
	{
		var editorPluginConfig = builder.Configuration.Get<EditorPluginConfig>();
		if (editorPluginConfig?.RunEditorBackend != true) return builder;

		builder.Services.Configure<EditorPluginConfig>(builder.Configuration);

		builder.Services.AddHostedService<BackendService>();
		builder.Services.AddSingleton<IBackendIpcApi, BackendIpcApi>();

		return builder;
	}


	public static IHost UseNGameEditor(this IHost host)
	{
		var options = host.Services.GetRequiredService<IOptions<EditorPluginConfig>>();
		var editorPluginConfig = options.Value;
		if (!editorPluginConfig.RunEditorBackend) return host;

		host.Run();
		Environment.Exit(0);
		return host;
	}
}
