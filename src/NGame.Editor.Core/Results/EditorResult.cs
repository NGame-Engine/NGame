using System;
using ErrorOr;

namespace NGame.Editor.Core.Results;



public static class EditorResult
{
	public static ErrorOr<Success> Try(Func<ErrorOr<Success>> action)
	{
		try
		{
			return action();
		}
		catch (Exception e)
		{
			return ToError(e);
		}
	}


	public static ErrorOr<T> Try<T>(Func<T> action)
	{
		try
		{
			return action();
		}
		catch (Exception e)
		{
			return ToError(e);
		}
	}


	private static Error ToError(Exception e) =>
		Error.Unexpected(code: e.GetType().Name, description: e.Message);
}



public static class EditorResultExtensions
{
	extension<T>(ErrorOr<T> result)
	{
		public ErrorOr<T> IfError(
			Action<IEnumerable<Error>> onError
		)
		{
			if (result.IsError) onError(result.Errors);
			return result;
		}
	}
}
