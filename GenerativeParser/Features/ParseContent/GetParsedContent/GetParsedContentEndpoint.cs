using API.Features.ParseContent.CreateJob.Contracts;
using API.Features.ParseContent.GetParsedContent;
using API.Filters;
using API.HttpHelpers;
using Common;
using Microsoft.AspNetCore.Mvc;

namespace API.Features.ParseContent.GetJobResult
{
	public static class GetParsedContentEndpoint
	{
		public static void MapGetParsedContentEndpoint(this IEndpointRouteBuilder app)
		{
			app.MapGet("/api/v1/parse-content/{jobId:guid}/result",
				async (Guid jobId,
				GetParsedContentHandler handler,
				CancellationToken cancellationToken) =>
				{
					var result = await handler.Handle(jobId, cancellationToken);

					if (result.IsFailure)
					{
						return result.Error.ToProblemDetailsResult();
					}

					return Results.Ok(result.Value);
				})
				.WithName("GetParsedContent")
				.Produces<GetParsedContentResponse>(StatusCodes.Status200OK)
				.Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
				.Produces<ProblemDetails>(StatusCodes.Status404NotFound)
				.Produces<ProblemDetails>(StatusCodes.Status409Conflict)
				.Produces<ProblemDetails>(StatusCodes.Status422UnprocessableEntity);
		}
	}
}
