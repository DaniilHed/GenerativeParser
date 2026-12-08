using Common;
using Common.Errors;
using Infrastructure.ParseContent.DataBaseContext;
using Microsoft.EntityFrameworkCore;
using ParseContentCore.ParseContent;

namespace API.Features.ParseContent.GetParsedContent
{
	public class GetParsedContentHandler(
		ILogger<GetParsedContentHandler> logger,
		ParseContentDbContext dbContext)
	{
		public async Task<Result<GetParsedContentResponse>> Handle(Guid jobId,CancellationToken cancellationToken= default)
		{
			logger.LogInformation("Fetching parse content result for job with Id: {JobId}", jobId);
			var job = await dbContext.ParseJobs
				.AsNoTracking()
				.Where(j => j.Id == jobId)
				.Select(j => new
				{
					j.Id,
					j.Result,
					j.Status,
					j.ErrorCode,
					j.ErrorMessage
				}).FirstOrDefaultAsync(cancellationToken);

			if (job is null)
			{
				logger.LogWarning("Job with Id:{JobId} does not exist in the current context", jobId);
				return ParsedContentJobErrors.NotFound(jobId);
			}
			if( job.Status is JobStatus.Failed)
			{
				var error = ParsedContentJobErrors.Failed(job.ErrorCode, job.ErrorMessage);
				logger.LogWarning("Job with Id:{JobId} failed with Code: {Code}", jobId,error.Code);
				return error;
			}

			if (job.Status is not JobStatus.Completed) 
			{
				logger.LogWarning("Job with Id: {JobId} is not completed yet, current status is {JobStatus}", jobId, job.Status);
				return ParsedContentJobErrors.NotCompleted(job.Status);
			}

			if(job.Result is null)
			{
				logger.LogWarning("Job with Id: {JobId} is completed, but result payload is null.", jobId);
				return ParsedContentJobErrors.ResultMissing(jobId);
			}
			
			return new GetParsedContentResponse(job.Id, job.Result);

		}
		
	}
}
