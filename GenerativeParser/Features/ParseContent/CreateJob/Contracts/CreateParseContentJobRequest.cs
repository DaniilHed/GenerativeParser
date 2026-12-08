namespace API.Features.ParseContent.CreateJob.Contracts
{
	public record CreateParseContentJobRequest
	(
		string ContentType,
		string Content
	);
}
