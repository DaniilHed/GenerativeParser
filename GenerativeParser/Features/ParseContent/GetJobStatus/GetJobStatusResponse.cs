namespace API.Features.ParseContent.GetJobStatus
{
	public record GetJobStatusResponse(Guid JobId, string JobStatus);
	
}
