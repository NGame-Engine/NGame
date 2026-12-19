using NGame.Editor.Core.Results;

namespace NGame.Editor.Core.Inspection;



internal sealed class ValueUpdater(Func<string?, Result> applyValue) : IValueUpdater
{
	public Result SetValue(string? serializedNewValue) =>
		Result.Try(() => applyValue(serializedNewValue));
}
