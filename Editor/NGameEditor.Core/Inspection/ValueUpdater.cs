using NGameEditor.Core.Results;

namespace NGameEditor.Core.Inspection;



internal sealed class ValueUpdater(Func<string?, Result> applyValue) : IValueUpdater
{
	public Result SetValue(string? serializedNewValue) =>
		Result.Try(() => applyValue(serializedNewValue));
}
