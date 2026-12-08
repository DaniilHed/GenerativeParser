namespace Contracts.Events
{
	public record ParseContentJobStatusUpdated
	(
		Guid JobId,
		string Status
	);
}
