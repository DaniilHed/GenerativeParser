


using Common;
using Contracts.DTOs;
using ParseContentCore.ParseContent;


namespace WorkerService.Features.ParseContent.Interfaces
{
	public interface IContentParser
	{
		string ContentType { get; }
		Result<IReadOnlyCollection<ParsedItem>> Parse(string content);
	}
}
