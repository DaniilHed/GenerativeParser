namespace API.Features.ParseContent.GetContentTypes
{
	public sealed class ContentTypesStartupService(
		IContentTypesStore typesStore,
		IServiceScopeFactory scopeFactory,
		ILogger<ContentTypesStartupService> logger) : IHostedService
	{
		public async Task StartAsync(CancellationToken cancellationToken)
		{
			if (!typesStore.IsEmpty)
			{
				return;
			}
			logger.LogInformation("Publishing content types request on startup.");

			using var scope = scopeFactory.CreateScope();
			var publisher = scope.ServiceProvider.GetRequiredService<RequestContentTypesPublisher>();
			await publisher.PublishAsync(cancellationToken);
		}

		public Task StopAsync(CancellationToken cancellationToken)=>Task.CompletedTask;
	}
}
