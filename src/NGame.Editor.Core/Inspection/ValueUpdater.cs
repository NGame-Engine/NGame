using System;
using ErrorOr;
using NGame.Editor.Core.Results;

namespace NGame.Editor.Core.Inspection;



internal sealed class ValueUpdater(Func<string?, ErrorOr<Success>> applyValue) : IValueUpdater
{
	public ErrorOr<Success> SetValue(string? serializedNewValue) =>
		TryHelper.Try(() => applyValue(serializedNewValue));
}
