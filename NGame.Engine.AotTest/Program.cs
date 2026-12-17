using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Assets.Storages;
using NGame.Engine;
using NGame.Engine.AotTest;

var builder = Host.CreateApplicationBuilder();

builder
	.AddNGame()
	.AddJsonContext(AotTestContext.Default);

using var app = builder.Build();

app.UseNGame();

NGame.Engine.AotTest.GeneratedTypes.Use(app);

var assetSerializerRegistry =
	app.Services.GetRequiredService<IAssetSerializerRegistry>();

var serializer = assetSerializerRegistry.GetByDiscriminator(
	"NGame.Engine.AotTest.ProbeAsset"
);

Console.WriteLine(serializer.GetType().Name);
