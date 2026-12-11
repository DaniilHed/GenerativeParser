using Contracts.Events;
using MassTransit;
using ParseContentCore.ParseContent;

namespace WorkerService.Features.ParseContent.Helpers
{
	public class ParseContentJobStatusPublisher(
		IPublishEndpoint publishEndpoint)
	{
		public async Task PublishAsync(Guid jobId, JobStatus status, CancellationToken cancellationToken = default)
		{
			await publishEndpoint.Publish(new ParseContentJobStatusUpdated(jobId, status.ToString()), cancellationToken);
		}
	}
}
