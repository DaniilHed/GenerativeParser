using Contracts.Events;
using FluentValidation;
using MassTransit;
using ParseContentCore.ParseContent;

namespace API.Features.ParseContent.Notifications
{
	public class ParseContentJobStatusConsumer(
		ParseContentJobStatusNotifier notifier,
		ILogger<ParseContentJobStatusConsumer> logger,
		IValidator<ParseContentJobStatusUpdated> validator
		) : IConsumer<ParseContentJobStatusUpdated>
	{
		public async Task Consume(ConsumeContext<ParseContentJobStatusUpdated> context)
		{
			var message= context.Message;
			var result = await validator.ValidateAsync(message);
			
			if ( !result.IsValid )
			{
				logger.LogError("Invalid {Event} forb JobId {JobId}: {Errors}",
					nameof(ParseContentJobStatusUpdated),
					message.JobId,
					string.Join(";", result.Errors.Select(e=>e.ErrorMessage)));
				throw new ValidationException(result.Errors);
			}
			var status = Enum.Parse<JobStatus>(message.Status, true);

			await notifier.SendJobStatusUpdateAsync(message.JobId, status, context.CancellationToken);
		}
	}
}
