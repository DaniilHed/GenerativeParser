using Common.Errors;
using Infrastructure.ParseContent.DataBaseContext;
using Microsoft.EntityFrameworkCore;
using ParseContentCore.ParseContent;




namespace WorkerService.Features.ParseContent.Helpers
{
	public class JobStatusUpdateHandler(
		ILogger<JobStatusUpdateHandler> logger,
		ParseContentDbContext dbContext,
		ParseContentJobStatusPublisher jobStatusPublisher)
	{
		public async Task HandleFailureAsync (string methodName,Error error,ParseContentJob job, CancellationToken cancellationToken)
		{
			ArgumentNullException.ThrowIfNull(job);
			ArgumentException.ThrowIfNullOrWhiteSpace(job.ContentType);

			logger.LogWarning(
					"{MethodName} failed for ContentType: {ContentType}. Code: {ErrorCode}, Description: {ErrorDescription}",
					methodName,
					job.ContentType,
					error.Code,
					error.Description);
			job.SetFailed(error.Code, error.Description!);
			await SaveAndPublishStatusUpdate(job, cancellationToken);
		}

		public async Task HandleSuccessAsync(ParseContentResult result, ParseContentJob job,CancellationToken cancellationToken)
		{
			ArgumentNullException.ThrowIfNull(result);
			ArgumentNullException.ThrowIfNull(job);
			logger.LogInformation(
				"Successfully parsed {RecordCount} records for ContentType: {ContentType}",
				result.RecordCount,
				job.ContentType);
			job.SetCompleted(result);

			await SaveAndPublishStatusUpdate(job, cancellationToken);
		}

		public async Task HandleProcessingAsync (ParseContentJob job,CancellationToken cancellationToken)
		{
			ArgumentNullException.ThrowIfNull(job);
			job.SetProcessing();
			await SaveAndPublishStatusUpdate(job,cancellationToken);
		}

		private async Task SaveAndPublishStatusUpdate (ParseContentJob job, CancellationToken cancellationToken)
		{
			await jobStatusPublisher.PublishAsync(job.Id, job.Status, cancellationToken);

			try
			{
				await dbContext.SaveChangesAsync(cancellationToken);
				logger.LogInformation("Persisted job {JobId} status transition to {Status}.",job.Id,job.Status);
			}
			catch (DbUpdateConcurrencyException ex)
			{
				logger.LogWarning(ex,"Concurrency conflict while saving parse status update to {Status} for job {JobId}.",
					job.Status,
					job.Id);
				throw;
			}
			catch (DbUpdateException ex)
			{
				logger.LogError(ex, "Failed to save parse status update to {Status} with job Id: {JobId}",
					job.Status,
					job.Id);
				throw;
			}
		}
	}
}
