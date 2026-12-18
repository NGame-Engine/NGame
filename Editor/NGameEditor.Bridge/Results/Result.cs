namespace NGameEditor.Bridge.Results;



public class Result(List<Error> errors)
{
	public List<Error> Errors { get; } = errors;
	public bool HasError => Errors.Count > 0;


	public string CombineErrorTitles() =>
		string.Join(
			Environment.NewLine,
			Errors.Select(x => x.Title)
		);


	public static Result Success() => new([]);
	public static Result<T> Success<T>(T result) => Result<T>.Success(result);


	public static ErrorResult Error(List<Error> errors) =>
		new(errors);


	public static ErrorResult Error(string title) =>
		new([new Error(title, "")]);


	public static ErrorResult Error(string title, string description) =>
		new([new Error(title, description)]);


	public static Result Try(Func<Result> action)
	{
		try
		{
			return action();
		}
		catch (Exception e)
		{
			return Error(e.Message, $"StackTrace: {e.StackTrace}");
		}
	}


	public static Result<TResult> Try<TResult>(Func<Result<TResult>> action)
	{
		try
		{
			return action();
		}
		catch (Exception e)
		{
			return Error(e.Message, $"StackTrace: {e.StackTrace}");
		}
	}


	public static Result<TResult> Try<TResult>(Func<TResult> action)
	{
		try
		{
			var result = action();
			return Success(result);
		}
		catch (Exception e)
		{
			return Error(e.Message, $"StackTrace: {e.StackTrace}");
		}
	}
}



public class ErrorResult(List<Error> errors) : Result(errors);



public class Result<T>(List<Error> errors, T? successValue) : Result(errors)
{
	public T? SuccessValue { get; } = successValue;


	public static Result<T> Success(T result) => new([], result);


	public static implicit operator Result<T>(ErrorResult errorResult) =>
		new(errorResult.Errors, default);


	public bool TryGetValue(out T successValue)
	{
		successValue = SuccessValue!;
		return HasError == false;
	}
}
