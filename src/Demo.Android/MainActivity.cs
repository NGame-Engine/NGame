using Demo.Core;
using Microsoft.Extensions.Hosting;
using NGame.Platform.Android;
using NGame.Platform.Android.Audio;

namespace Demo.Android;

[Activity(Label = "Demo.Android", MainLauncher = true)]
public class MainActivity : Activity
{
	private IHost? _host;


	protected override void OnCreate(Bundle? savedInstanceState)
	{
		base.OnCreate(savedInstanceState);

		var builder = Host.CreateApplicationBuilder();

		builder
			.AddDemoCore()
			.AddNGameAndroidPlatform(Assets);

		_host = builder.Build();
		_host.UseDemoCore().UseAndroidAudio();
	}


	protected override void OnResume()
	{
		base.OnResume();
		_host?.ResumeAndroidAudio();
	}


	protected override void OnPause()
	{
		_host?.PauseAndroidAudio();
		base.OnPause();
	}


	protected override void OnDestroy()
	{
		_host?.Dispose();
		_host = null;

		base.OnDestroy();
	}
}
