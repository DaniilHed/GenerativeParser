

namespace ParseContentCore.ParseContent
{
	public record ParseContentResult
	(
		int RecordCount,
		IReadOnlyCollection<ParsedItem> Data
	);
}
