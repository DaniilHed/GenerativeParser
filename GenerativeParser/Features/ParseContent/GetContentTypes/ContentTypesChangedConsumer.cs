using Contracts.DTOs;
using MassTransit;

namespace API.Features.ParseContent.GetContentTypes
{
	public class ContentTypesChangedConsumer(
		IContentTypesStore typesStore,
		ILogger<ContentTypesChangedConsumer> logger) : IConsumer<ContentTypesChanged>
	{
		public Task Consume(ConsumeContext<ContentTypesChanged> context)
		{
			var contentTypes = context.Message.Types;
			if (contentTypes is null || contentTypes.Count == 0)
			{
				logger.LogWarning("Received empty {EventName}; keeping existing content types store ({ExistingCount} types).",
					nameof(ContentTypesChanged),
					typesStore.Count);

				return Task.CompletedTask;
			}

			typesStore.Update(contentTypes);
			logger.LogInformation("Updating content types store. New store types count: {TypesCount}", typesStore.Count);

			return Task.CompletedTask;
		}
	}
}
