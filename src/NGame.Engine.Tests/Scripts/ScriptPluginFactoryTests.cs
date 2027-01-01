using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Scripts;

namespace NGame.Engine.Tests.Scripts;



public class ScriptPluginFactoryTests
{
	[Fact]
	public void Create_KeepsScopeAliveUntilRelease()
	{
		// Arrange
		var disposedMarkers = new List<DisposableMarker>();
		var builder = Host.CreateApplicationBuilder();
		builder.AddNGame();
		builder.Services.AddScoped(_ =>
		{
			var marker = new DisposableMarker();
			disposedMarkers.Add(marker);
			return marker;
		});

		using var app = builder.Build();
		var factory = app.Services.GetRequiredService<ScriptPluginFactory>();

		// Act
		var plugin = factory.Create(Guid.NewGuid());
		var marker = plugin.Services.GetRequiredService<DisposableMarker>();
		factory.Release(plugin);

		// Assert
		marker.Disposed.Should().BeTrue();
	}


	private sealed class DisposableMarker : IDisposable
	{
		public bool Disposed { get; private set; }

		public void Dispose() => Disposed = true;
	}
}
