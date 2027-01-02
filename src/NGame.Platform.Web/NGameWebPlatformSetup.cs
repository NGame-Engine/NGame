using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using NGame.Platform.Web.Applications;
using NGame.Platform.Web.Audio;
using NGame.Platform.Web.Rendering;

namespace NGame.Platform.Web;



public static class NGameWebPlatformSetup
{
	private const string AppSettingsFileName = "ngame-appsettings.json";
	private const string FallbackAppSettingsFileName = "appsettings.json";


	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddNGameWebPlatform(
			string canvasSelector = "#canvas"
		)
		{
			builder.Environment.ContentRootFileProvider = new WebFileProvider();

			var appSettings =
				WebFileInterop.ReadText(AppSettingsFileName) ??
				WebFileInterop.ReadText(FallbackAppSettingsFileName);

			if (appSettings != null)
			{
				using var stream = new MemoryStream(Encoding.UTF8.GetBytes(appSettings));
				builder.Configuration.AddJsonStream(stream);
			}

			return builder
				.AddWebAudio()
				.AddWebOpenGl2D(canvasSelector);
		}
	}



	extension(IHost app)
	{
		public IHost UseNGameWebPlatform() =>
			app
				.UseWebAudio()
				.UseWebOpenGl2D();
	}
}
