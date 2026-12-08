using Microsoft.AspNetCore.SignalR;


namespace API.Features.ParseContent.Notifications
{
	public class ParseContentHub(ILogger<ParseContentHub> logger) : Hub
	{
		public async Task JoinJobGroup(string jobId)
		{
			await Groups.AddToGroupAsync(Context.ConnectionId, jobId);
			logger.LogInformation("Client {ConnectionId} joined job group {JobId}",Context.ConnectionId,jobId);
		}

		public async Task LeaveJobGroup(string jobId)
		{
			await Groups.RemoveFromGroupAsync(Context.ConnectionId, jobId);
			logger.LogInformation("Client {ConnectionId} left job group {JobId}",Context.ConnectionId,jobId);
		}
	}
}
