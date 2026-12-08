using API.Features.ParseContent.CreateJob.Contracts;
using API.Filters;
using API.HttpHelpers;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using ParseContentCore.ParseContent;

namespace API.Features.ParseContent.CreateJob
{
	// Endpoint for parcing content feature made with following Minimal API and Result patterns 
	public static class CreateParseContentJobEndpoint
	{
		public static void MapCreateParseContentJobEndpoint(this IEndpointRouteBuilder app)
		{
			app.MapPost("/api/v1/parse-content", 
				async (CreateParseContentJobRequest request,
				CreateParseContentJobHandler handler,
				CancellationToken cancellationToken) =>
				{
					var result = await handler.Handle(request, cancellationToken);

					if (result.IsFailure)
					{
						return result.Error.ToProblemDetailsResult();
					}

					return Results.Accepted($"/api/v1/parse-content/{result.Value.JobId}",result.Value);
				}
			)
			.WithName("CreateParseContentJob")
			.Accepts<CreateParseContentJobRequest>("application/json")
			.Produces<CreateParseContentJobResponse>(StatusCodes.Status202Accepted)
			.Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
			.Produces<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)
			.ProducesValidationProblem(StatusCodes.Status400BadRequest)
			.AddEndpointFilter<ValidationFilter<CreateParseContentJobRequest>>();
		}

	}
}
