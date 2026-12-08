using Common.Errors;

namespace API.HttpHelpers
{
	public static class ApiProblemDetailsFactory
	{
		public static IResult Create(
		int statusCode,
		string title,
		string? detail = null,
		string? errorCode = null,
		IDictionary<string, object?>? extensions = null)
		{
			var problemExtensions = new Dictionary<string, object?>();

			if (!string.IsNullOrWhiteSpace(errorCode))
			{
				problemExtensions["code"] = errorCode;
			}

			if (extensions is not null)
			{
				foreach (var (key, value) in extensions)
				{
					problemExtensions[key] = value;
				}
			}

			return Results.Problem(
				statusCode: statusCode,
				title: title,
				detail: detail,
				extensions: problemExtensions.Count > 0 ? problemExtensions : null);
		}

		public static IResult Create(
			Error error,
			int statusCode,
			string title,
			IDictionary<string, object?>? extensions = null)
		{
			return Create(
				statusCode: statusCode,
				title: title,
				detail: error.Description,
				errorCode: error.Code,
				extensions: extensions);
		}
	}
}
