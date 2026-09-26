namespace NGame.Engine;



public class Wait
{
	private Wait(bool isRealtime, TimeSpan timeSpan)
	{
		IsRealtime = isRealtime;
		TimeSpan = timeSpan;
	}


	public bool IsRealtime { get; }
	public TimeSpan TimeSpan { get; }


	public static Wait NextFrame() => new(false, TimeSpan.Zero);


	public static Wait SimulatedTime(TimeSpan timeSpan) =>
		new(false, timeSpan);


	public static Wait Realtime(TimeSpan timeSpan) =>
		new(true, timeSpan);
}
