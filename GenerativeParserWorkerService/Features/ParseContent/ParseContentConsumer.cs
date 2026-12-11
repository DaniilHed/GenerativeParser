using Common.Errors;
using Contracts.DTOs;
using Infrastructure.ParseContent.DataBaseContext;

using MassTransit;
using Microsoft.EntityFrameworkCore;
using ParseContentCore.ParseContent;
using WorkerService.Features.ParseContent.Helpers;
using WorkerService.Features.ParseContent.Interfaces;
using WorkerService.Features.ParseContent.JobStatusUpdate;



namespace WorkerService.Features.ParseContent
{
	public class ParseContentConsumer(
		ParseContentDbContext dbContext,
		IBase64Decoder base64Decoder,
		IContentParserFactory processorFactory,
		ILogger<ParseContentConsumer> logger,
		ParseContentPipeline pipeline,
		JobStatusUpdateHandler statusUpdateHandler
		) : IConsumer<ParseContentCommand>
	{
		public async Task Consume(ConsumeContext<ParseContentCommand> context)
		{
			var cancellationToken = context.CancellationToken;
			var jobId = context.Message.JobId;

			using var logScope = logger.BeginScope(new Dictionary<string, object?>
			{
				["JobId"] = jobId,
				["MessageId"] = context.MessageId
			});

			var job = await dbContext.ParseJobs.FirstOrDefaultAsync(j => j.Id == jobId, cancellationToken);

			if (job is null)
			{
				logger.LogWarning("Parse job was not found in database.");
				return;
			}

			if (job.Status is not JobStatus.Pending)
			{
				logger.LogInformation(
					"Skipping parse job because current status is {CurrentStatus} (expected {ExpectedStatus}).",
					job.Status,
					JobStatus.Pending);
				return;
			}

			await statusUpdateHandler.HandleProcessingAsync(job, cancellationToken);

			var pipelineResult = pipeline.Execute(job);
			if (pipelineResult.IsFailure)
			{
				await statusUpdateHandler.HandleFailureAsync(pipelineResult.Error,job,cancellationToken);
				return;
			}

			await statusUpdateHandler.HandleSuccessAsync(pipelineResult.Value, job, cancellationToken);
		}

		private PipelineOutcome ExecuteParsePipeline(ParseContentJob job)
		{
			var decodedResult = base64Decoder.Decode(job.Content);
			if (decodedResult.IsFailure)
			{
				return PipelineOutcome.Failure(nameof(base64Decoder.Decode), decodedResult.Error);
			}

			var parserResult = processorFactory.GetParser(job.ContentType);
			if (parserResult.IsFailure)
			{
				return PipelineOutcome.Failure(nameof(processorFactory.GetParser), parserResult.Error);
			}

			var parsedResult = parserResult.Value.Parse(decodedResult.Value);
			if (parsedResult.IsFailure)
			{
				return PipelineOutcome.Failure(nameof(IContentParser.Parse), parsedResult.Error);
			}

			var summary = new ParseContentResult(parsedResult.Value.Count, parsedResult.Value);
			return PipelineOutcome.Success(summary);
		}

		private sealed record PipelineOutcome(
			bool IsFailure,
			string FailedStep,
			Error Error,
			ParseContentResult Result)
		{
			public static PipelineOutcome Failure(string step, Error error) =>new(true, step, error, default!);
			public static PipelineOutcome Success(ParseContentResult result) =>new(false, string.Empty, default!, result);
		}
	}
}
