using System;
using System.Collections.Generic;
using System.Linq;
using ErrorOr;

namespace NGame.Editor.Core.Results;



public static class EditorResultExtensions
{
	public static ErrorOr<T> IfError<T>(
		this ErrorOr<T> result,
		Action<IEnumerable<Error>> onError
	)
	{
		if (result.IsError) onError(result.Errors);
		return result;
	}


	public static string CombineErrorTitles<T>(this ErrorOr<T> result) =>
		string.Join(Environment.NewLine, result.Errors.Select(error => error.Code));
}
