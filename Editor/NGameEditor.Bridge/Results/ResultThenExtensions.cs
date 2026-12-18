namespace NGameEditor.Bridge.Results;



public static class ResultThenExtensions
{
	public static Result Then(this Result result, Action onSuccess)
	{
		if (result.HasError) return result;
		onSuccess();
		return Result.Success();
	}


	public static Result Then<TInput>(
		this Result<TInput> result,
		Action<TInput> onSuccess
	)
	{
		if (result.HasError) return result;

		onSuccess(result.SuccessValue!);
		return Result.Success();
	}


	public static Result<TReturn> Then<TReturn>(
		this Result result,
		Func<TReturn> onSuccess
	) =>
		result.HasError
			? Result.Error(result.Errors)
			: Result.Success(onSuccess());


	public static Result<TReturn> Then<TReturn>(
		this Result result,
		Func<Result<TReturn>> onSuccess
	) =>
		result.HasError
			? Result.Error(result.Errors)
			: onSuccess();


	public static Result Then<TInput>(
		this Result<TInput> result,
		Func<TInput, Result> onSuccess
	) =>
		result.HasError
			? Result.Error(result.Errors)
			: onSuccess(result.SuccessValue!);


	public static Result<TReturn> Then<TInput, TReturn>(
		this Result<TInput> result,
		Func<TInput, TReturn> onSuccess
	) =>
		result.HasError
			? Result.Error(result.Errors)
			: Result.Success(onSuccess(result.SuccessValue!));


	public static Result<TReturn> Then<TInput, TReturn>(
		this Result<TInput> result,
		Func<TInput, Result<TReturn>> onSuccess
	) =>
		result.HasError
			? Result.Error(result.Errors)
			: onSuccess(result.SuccessValue!);
}
