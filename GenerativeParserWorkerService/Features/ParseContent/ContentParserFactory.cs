

using Common;
using GenerativeParserWorkerService.Features.ParseContent;
using WorkerService.Features.ParseContent.Interfaces;

namespace WorkerService.Features.ParseContent
{
	public class ContentParserFactory(IEnumerable<IContentParser> parsers) : IContentParserFactory
	{
		private readonly IReadOnlyList<string> _supportedTypes =
			parsers.Select(p => p.ContentType)
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToArray();
		private readonly Dictionary<string, IContentParser> _parsers= 
			parsers.ToDictionary(p=>p.ContentType, StringComparer.OrdinalIgnoreCase);
		public IReadOnlyList<string> GetSupportedTypes()=> _supportedTypes;
		
		public Result<IContentParser>  GetParser(string type)
		{
			if(_parsers.TryGetValue(type,out var parser))
			{
				return Result.Success(parser);
			}

			return ParseContentErrors.UnsupportedType;

		}
	}
}
