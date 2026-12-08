using API.Features.ParseContent.GetParsedContent;
using API.HttpHelpers;
using Microsoft.AspNetCore.Mvc;

namespace API.Features.ParseContent.GetJobStatus
{
	public static class GetParseJobStatusEndpoint
	{
		public static void MapGetParseJobStatusEndpoint(this IEndpointRouteBuilder app)
		{
			app.MapGet("/api/v1/parse-content/{jobId:guid}",
				async (Guid jobId,
				GetJobStatusHandler handler,
				CancellationToken cancelationToken) =>
				{
					var result = await handler.Handle(jobId, cancelationToken);
					if (result.IsFailure)
					{
						return result.Error.ToProblemDetailsResult();
					}

					return Results.Ok(result.Value);
				})
				.WithName("GetParseJobStatus")
				.Produces<GetParsedContentResponse>(StatusCodes.Status200OK)
				.Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
				.Produces<ProblemDetails>(StatusCodes.Status404NotFound);
		}
	}
}
