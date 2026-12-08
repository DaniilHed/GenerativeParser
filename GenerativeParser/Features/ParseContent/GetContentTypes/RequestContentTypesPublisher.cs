using Contracts.DTOs;
using MassTransit;

namespace API.Features.ParseContent.GetContentTypes
{
	public class RequestContentTypesPublisher(IPublishEndpoint publishEndpoint)
	{
		public async Task PublishAsync ( CancellationToken cancellationToken)
		{
			await publishEndpoint.Publish(new RequestContentTypes(), cancellationToken);
		}
	}
}
