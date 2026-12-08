using API.HttpHelpers;
using Microsoft.AspNetCore.Mvc;


namespace GenerativeParser.Middleware;

public sealed class GlobalExceptionMiddleware(
	RequestDelegate next,
	ILogger<GlobalExceptionMiddleware> logger)
{
	public async Task InvokeAsync(HttpContext context)
	{
		try
		{
			await next(context);
		}
		catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
		{
			logger.LogInformation("Request was aborted by the client for path {Path}.",context.Request.Path);
		}
		catch (Exception ex)
		{
			logger.LogError(ex,
				"Unhandled exception while processing {Method} {Path}.",
				context.Request.Method,
				context.Request.Path);

			await HandleExceptionAsync(context);
		}
	}

	private async Task HandleExceptionAsync(HttpContext context)
	{
		if (context.Response.HasStarted)
		{
			logger.LogWarning("Cannot write ProblemDetails response because headers have already been sent for {Path}.",context.Request.Path);
			return;
		}

		context.Response.Clear();

		var problemResult = ApiProblemDetailsFactory.Create(
			statusCode: StatusCodes.Status500InternalServerError,
			title: "Server Error",
			detail: "An internal server error occurred. Please try again later.",
			errorCode: "Server.UnhandledException",
			extensions: new Dictionary<string, object?>
			{
				["instance"] = context.Request.Path.Value,
				["traceId"] = context.TraceIdentifier
			});

		await problemResult.ExecuteAsync(context);
	}
}
