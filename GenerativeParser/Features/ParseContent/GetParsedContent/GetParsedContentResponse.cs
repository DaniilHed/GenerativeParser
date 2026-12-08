using ParseContentCore.ParseContent;

namespace API.Features.ParseContent.GetParsedContent
{
	public record GetParsedContentResponse(Guid JobId, ParseContentResult ParsedContent);
}
