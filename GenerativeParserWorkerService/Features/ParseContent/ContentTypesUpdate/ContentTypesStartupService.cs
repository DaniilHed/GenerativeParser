using WorkerService.Features.ParseContent.Interfaces;

namespace WorkerService.Features.ParseContent.ContentTypesUpdate
{
	public sealed class ContentTypesStartupService(
		IServiceScopeFactory scopeFactory,
		IContentParserFactory parserFactory,
		ILogger<ContentTypesStartupService> logger) : IHostedService
	{
		public async Task StartAsync(CancellationToken cancellationToken)
		{
			var contentTypes= parserFactory.GetSupportedTypes();
			using var scope = scopeFactory.CreateScope();

			var publisher= scope.ServiceProvider.GetRequiredService<ContentTypesPublisher>();

			await publisher.PublishAsync(contentTypes, cancellationToken);

			logger.LogInformation("Published {ContentTypesCount} supported content types on worker startup.", contentTypes.Count);
		}

		public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
	}
}
