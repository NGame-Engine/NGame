namespace NGameEditor.Bridge.Results;



public static class ResultIfErrorExtensions
{
	public static Result IfError(
		this Result result,
		Action<IEnumerable<Error>> onError
	)
	{
		if (result.HasError) onError(result.Errors);
		return result;
	}


	public static Result<TResult> IfError<TResult>(
		this Result<TResult> result,
		Action<IEnumerable<Error>> onError
	)
	{
		if (result.HasError) onError(result.Errors);
		return result;
	}
}
