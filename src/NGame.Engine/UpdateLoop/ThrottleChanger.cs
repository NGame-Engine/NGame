namespace NGame.UpdateLoop;



/// <summary>
/// Maybe use later, just stowing it away for now
/// </summary>
internal class ThrottleChanger(ThreadThrottler threadThrottler)
{
	public void OnMinimized()
	{
		threadThrottler.SetToStandard();
	}


	public void OnMaximized()
	{
		threadThrottler.SetMaxFrequency(15);
	}
}
