using API.Features.ParseContent.CreateJob.Contracts;

namespace API.Features.ParseContent.GetContentTypes
{
	public static class GetContentTypesEndpoint
	{
		public static void MapGetContentTypesEndpoint(this IEndpointRouteBuilder app)
		{
			app.MapGet("/content-types",async(IContentTypesStore typesStore) =>
				{
					return Results.Ok(new GetContentTypesResponse(typesStore.GetAll()));
				})
				.WithName("GetContentTypes")
				.Produces<GetContentTypesResponse>(StatusCodes.Status200OK);
		}

	}
}
