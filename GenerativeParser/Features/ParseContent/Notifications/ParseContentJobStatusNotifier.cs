

using Microsoft.AspNetCore.SignalR;
using ParseContentCore.ParseContent;


namespace API.Features.ParseContent.Notifications
{
	public class ParseContentJobStatusNotifier(IHubContext<ParseContentHub> hubContext)
	{
		public Task SendJobStatusUpdateAsync(Guid jobId,JobStatus status,CancellationToken cancellationToken = default)
		{
			return hubContext.Clients.Group(jobId.ToString()).SendAsync("ReceiveJobStatusUpdate",status.ToString(),cancellationToken);
		}
	}
}
