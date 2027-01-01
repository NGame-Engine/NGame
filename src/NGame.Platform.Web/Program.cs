using System;
using System.Diagnostics;
using System.Runtime.InteropServices.JavaScript;
using System.Threading.Tasks;
using NGame.Platform.Web;

/*
Console.WriteLine("Hello, Browser!");

if (args.Length == 1 && args[0] == "start")
	StopwatchSample.Start();

while (true)
{
	StopwatchSample.Render();
	await Task.Delay(1000);
}



partial class StopwatchSample
{
	private static Stopwatch stopwatch = new();

	public static void Start() => stopwatch.Start();


	public static void Render() =>
		SetInnerText("#time", stopwatch.Elapsed.ToString(@"mm\:ss"));


	[JSImport("dom.setInnerText", "main.js")]
	internal static partial void SetInnerText(string selector, string content);


	[JSExport]
	internal static bool Toggle()
	{
		if (stopwatch.IsRunning)
		{
			stopwatch.Stop();
			return false;
		}
		else
		{
			stopwatch.Start();
			return true;
		}
	}


	[JSExport]
	internal static void Reset()
	{
		if (stopwatch.IsRunning)
			stopwatch.Restart();
		else
			stopwatch.Reset();

		Render();
	}


	[JSExport]
	internal static bool IsRunning() => stopwatch.IsRunning;
}
*/



public static partial class Renderer
{
	public static void Main() { }


	[JSExport]
	public static bool Start() => Gl.gl_init() != 0;


	[JSExport]
	public static void Frame(double timeMs)
	{
		float t = (float)(timeMs * 0.001);
		Gl.gl_clear(0.1f, 0.2f * (t % 1f), 0.4f, 1f);
	}
}
