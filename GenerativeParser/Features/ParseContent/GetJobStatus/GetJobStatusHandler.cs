using API.Features.ParseContent.GetParsedContent;
using Common;
using Infrastructure.ParseContent.DataBaseContext;
using Microsoft.EntityFrameworkCore;

namespace API.Features.ParseContent.GetJobStatus
{
	public sealed class GetJobStatusHandler(
		ILogger<GetJobStatusHandler> logger,
		ParseContentDbContext dbContext)
	{
		public async Task<Result<GetJobStatusResponse>> Handle (Guid jobId, CancellationToken cancellationToken= default)
		{
			logger.LogInformation("Fetching status for parse content job with Id: {JobId}", jobId);

			var job = await dbContext.ParseJobs
				.AsNoTracking()
				.Where(j => j.Id == jobId)
				.Select(j => new
				{
					j.Id,
					j.Status
				}).FirstOrDefaultAsync(cancellationToken);

			if (job is null) 
			{
				logger.LogWarning("Job with Id:{JobId} does not exist in the current context", jobId);
				return ParsedContentJobErrors.NotFound(jobId);
			}
			return new GetJobStatusResponse(job.Id, job.Status.ToString());
		}

	}
}
