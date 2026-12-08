using Contracts.DTOs;
using MassTransit;
using WorkerService.Features.ParseContent.Interfaces;

namespace WorkerService.Features.ParseContent.ContentTypesUpdate
{
	public sealed class RequestContentTypesConsumer(
		IContentParserFactory parserFactory,
		ContentTypesPublisher publisher):IConsumer<RequestContentTypes>
	{
		public async Task Consume(ConsumeContext<RequestContentTypes> context)
		{
			var contentTypes= parserFactory.GetSupportedTypes();
			await publisher.PublishAsync(contentTypes,context.CancellationToken);
		}

		
	}
}
