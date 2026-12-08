

using Common;


namespace WorkerService.Features.ParseContent.Interfaces
{
	public interface IContentParserFactory
	{
		Result<IContentParser> GetParser(string type);
		IReadOnlyList<string> GetSupportedTypes();
	}
}
