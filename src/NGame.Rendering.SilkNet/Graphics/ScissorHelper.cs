using NGame.Rendering.SilkNet.Apis;

namespace NGame.Rendering.SilkNet.Graphics;



internal static class ScissorHelper
{
	public static void Apply(GlApi lowLevel, ScissorRect? scissor)
	{
		if (scissor is not { } rect)
		{
			lowLevel.SetScissorEnabledStatus(false);
			return;
		}

		var viewport = lowLevel.ViewportSize;
		var y = (int)viewport.Y - (rect.Y + rect.Height);
		lowLevel.SetScissorEnabledStatus(true);
		lowLevel.ApplyScissor(
			rect.X,
			y,
			(uint)Math.Max(0, rect.Width),
			(uint)Math.Max(0, rect.Height)
		);
	}
}
