using System;
using System.Collections.Generic;
using ErrorOr;
using Microsoft.Extensions.Logging;

namespace NGame.Editor.Core.Results;



public static class LoggerExtensions
{
	public static void Log(this ILogger logger, Error error)
	{
		if (string.IsNullOrEmpty(error.Description))
		{
			logger.LogError("{Title}", error.Code);
			return;
		}

		logger.LogError(
			"{Title}{NewLine}{Description}",
			error.Code,
			Environment.NewLine,
			error.Description
		);
	}


	public static void Log(this ILogger logger, IEnumerable<Error> errors)
	{
		foreach (var error in errors)
		{
			logger.Log(error);
		}
	}
}
