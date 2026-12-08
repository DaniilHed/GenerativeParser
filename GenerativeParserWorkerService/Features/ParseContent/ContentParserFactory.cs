

using Common;
using ParseContentCore.ParseContent.Errors;
using WorkerService.Features.ParseContent.Interfaces;

namespace WorkerService.Features.ParseContent
{
	public class ContentParserFactory(IEnumerable<IContentParser> parsers) : IContentParserFactory
	{
		private readonly Dictionary<string, IContentParser> _parsers= 
			parsers.ToDictionary(p=>p.ContentType, StringComparer.OrdinalIgnoreCase);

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
