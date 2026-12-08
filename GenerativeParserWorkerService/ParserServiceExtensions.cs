using WorkerService.Features.ParseContent.Interfaces;
using WorkerService.Features.ParseContent.Parsers;

namespace WorkerService
{
	public static class ParserServiceExtensions
	{
		public static IServiceCollection ConfigureParsers (this IServiceCollection services)
		{
			services.AddTransient<IContentParser, InternalJsonContentParser>();
			services.AddTransient<IContentParser, CsvContentParser>();
			return services;
		}
	}
}
