using API.Features.ParseContent.CreateJob;
using API.Features.ParseContent.GetContentTypes;
using API.Features.ParseContent.GetJobResult;
using API.Features.ParseContent.GetJobStatus;
using API.Features.ParseContent.GetParsedContent;
using FluentValidation;
using GenerativeParser.Features.ParseContent.Validation;

namespace API.Features.ParseContent
{
	public static class ParseContentFeatureExtensions
	{
		public static IServiceCollection AddParseContentFeature(this IServiceCollection services)
		{
			services.AddValidatorsFromAssemblyContaining<CreateParseContentJobRequestValidator>();

			services.AddScoped<CreateParseContentJobHandler>();
			services.AddScoped<GetJobStatusHandler>();
			services.AddScoped<GetParsedContentHandler>();

			services.AddSingleton<IContentTypesStore, ContentTypesStore>();
			services.AddScoped<RequestContentTypesPublisher>();
			services.AddHostedService<ContentTypesStartupService>();

			return services;
		}

		public static IEndpointRouteBuilder MapParseContentEndpoints(this IEndpointRouteBuilder app)
		{
			var group = app.MapGroup("/api/v1/parse-content")
			.WithTags("ParseContent");

			app.MapCreateParseContentJobEndpoint();
			app.MapGetParseJobStatusEndpoint();
			app.MapGetParsedContentEndpoint();
			app.MapGetContentTypesEndpoint();

			return app;
		}
	}
}
