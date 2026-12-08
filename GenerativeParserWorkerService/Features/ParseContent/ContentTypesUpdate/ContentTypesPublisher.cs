using Contracts.DTOs;
using MassTransit;

namespace WorkerService.Features.ParseContent.ContentTypesUpdate
{
	public class ContentTypesPublisher(IPublishEndpoint publishEndpoint)
	{
		public async Task PublishAsync(IReadOnlyList<string> types, CancellationToken cancellationToken)
		{
			await publishEndpoint.Publish(new ContentTypesChanged(types), cancellationToken);
		}
	}
}
