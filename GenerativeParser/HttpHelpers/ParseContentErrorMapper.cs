using Common.Errors;

namespace API.HttpHelpers
{
	public static class ParseContentErrorMapper
	{
		public static IResult ToProblemDetailsResult (this Error error)
		{
			var (StatusCode, title) = error.Code switch
			{
				"Job.NotCompleted" => (StatusCodes.Status409Conflict, "Parse Job Not Completed"),
				"Job.ResultMissing" => (StatusCodes.Status404NotFound, "Parse Job Result Missing"),
				_ => error.Type switch
				{
					ErrorType.Validation => (StatusCodes.Status400BadRequest, "Validation Error"),
					ErrorType.NotFound => (StatusCodes.Status404NotFound, "Resource Not Found"),
					ErrorType.Conflict => (StatusCodes.Status409Conflict, "Conflict"),
					ErrorType.Failure => (StatusCodes.Status422UnprocessableEntity, "Processing Failed"),
					_ => (StatusCodes.Status400BadRequest, "Bad Request")
				}
			};
			return ApiProblemDetailsFactory.Create(error,StatusCode,title);
		}
	}
}
