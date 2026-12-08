
using Common;
using MassTransit;
using Infrastructure.ParseContent.DataBaseContext;
using Common.Errors;
using Microsoft.EntityFrameworkCore;
using ParseContentCore.ParseContent;
using Contracts.DTOs;
using API.Features.ParseContent.CreateJob.Contracts;



namespace API.Features.ParseContent.CreateJob
{
	// Hadnler that uses specialised classes to handle parsing and return coorrect response
	public class CreateParseContentJobHandler(
		ILogger<CreateParseContentJobHandler> logger,
		ParseContentDbContext dbContext,
		IPublishEndpoint publishEndpoint
		) 
	{
		public async Task<Result<CreateParseContentJobResponse>> Handle(CreateParseContentJobRequest request, CancellationToken cancellationToken = default)
		{
			logger.LogInformation("Creating job for ContentType: {ContentType}", request.ContentType);


			var job = ParseContentJob.Create(request.ContentType, request.Content);
			dbContext.ParseJobs.Add(job);

			await publishEndpoint.Publish(new ParseContentCommand(job.Id), cancellationToken);

			try
			{
				await dbContext.SaveChangesAsync(cancellationToken);
			}
			catch (DbUpdateException ex) 
			{
				logger.LogError("Saving job with {JobId} to data base Canceled", job.Id);
				return CreateJobErrors.SaveFailed(job.Id);
			}
			logger.LogInformation("Created parse job with Id: {JobId} and status {Status}.",job.Id,job.Status);

			return new CreateParseContentJobResponse(job.Id,job.Status.ToString());
		}
	}
}
