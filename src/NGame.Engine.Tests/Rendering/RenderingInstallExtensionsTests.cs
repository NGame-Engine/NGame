using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Rendering;
using NSubstitute;

namespace NGame.Engine.Tests.Rendering;



public class RenderingInstallExtensionsTests
{
	[Fact]
	public void AddSceneRendering_RegistersPassAndServices()
	{
		var builder = Host.CreateApplicationBuilder();
		builder.AddNGame().AddSceneRendering();
		builder.Services.AddSingleton(Substitute.For<ITextureFactory>());
		builder.Services.AddSingleton(Substitute.For<ITextureImageDecoder>());
		using var app = builder.Build();

		app.UseNGame().UseSceneRendering();

		app.Services.GetRequiredService<SceneRenderPass>().Should().NotBeNull();
		app.Services.GetRequiredService<SceneCamera>().Should().NotBeNull();
		app.Services.GetServices<IRenderPass>()
			.Should()
			.Contain(item => item is SceneRenderPass);
	}
}
