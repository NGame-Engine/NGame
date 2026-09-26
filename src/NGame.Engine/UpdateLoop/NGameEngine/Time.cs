#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public sealed class Time
{
	/// <summary>
	/// Gets or sets the time factor.<br/>
	/// This value controls how much the warped time flows, this includes physics, animations and particles.
	/// A value between 0 and 1 will slow time, a value above 1 will make it faster.
	/// </summary>
	/// <value>The multiply factor, a double value higher or equal to 0</value>
	public double Factor
	{
		get;
		set => field = Math.Max(0.0d, value);
	} = 1.0d;


	/// <summary>
	/// The amount of times Update() has been called.
	/// </summary>
	public int UpdateCount { get; private set; }

	/// <summary>
	/// The amount of times Draw() has been called.
	/// </summary>
	public int DrawCount { get; private set; }

	/// <summary>
	/// The game time since the last update.
	/// </summary>
	public TimeSpan UpdateDelta { get; private set; } = TimeSpan.Zero;

	/// <summary>
	/// The real time since the last update, unaffected by the <see cref="Factor"/>.
	/// </summary>
	public TimeSpan UpdateDeltaUnscaled { get; private set; } = TimeSpan.Zero;

	/// <summary>
	/// The game time since the last Draw() call.
	/// </summary>
	public TimeSpan DrawDelta { get; private set; } = TimeSpan.Zero;


	/// <summary>
	/// The total game time since the start of the application.
	/// </summary>
	public TimeSpan TotalTime { get; private set; } = TimeSpan.Zero;

	/// <summary>
	/// The total real time since the start of the application,
	/// unaffected by the <see cref="Factor"/>.
	/// </summary>
	public TimeSpan TotalTimeUnscaled { get; private set; } = TimeSpan.Zero;


	public void UpdateTime(TimeSpan elapsedTime)
	{
		UpdateDelta = elapsedTime * Factor;
		TotalTime += UpdateDelta;

		UpdateDeltaUnscaled = elapsedTime;
		TotalTimeUnscaled += UpdateDeltaUnscaled;

		UpdateCount++;
	}


	public void UpdateDrawTime(TimeSpan elapsedTime)
	{
		DrawDelta = elapsedTime * Factor;
		DrawCount++;
	}
}
