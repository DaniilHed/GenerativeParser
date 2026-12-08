using Contracts.Events;
using FluentValidation;
using MassTransit.Contracts.JobService;

namespace API.Features.ParseContent.Notifications
{
	public class ParseContentJobStatusUpdateValidator: AbstractValidator<ParseContentJobStatusUpdated>
	{
		private static readonly HashSet<string> ValidStatuses = new(Enum.GetNames<JobStatus>(), StringComparer.OrdinalIgnoreCase);
		public ParseContentJobStatusUpdateValidator()
		{
			RuleFor(x=>x.JobId)
				.NotEmpty()
				.WithMessage("Field 'jobId' cannot be empty");

			RuleFor(x => x.Status)
				.NotEmpty()
				.WithMessage("Field 'status' cannot be empty")
				.Must(status => ValidStatuses.Contains(status.Trim()))
				.WithMessage($"Field 'status' must be one of: {string.Join(", ", Enum.GetNames<JobStatus>())}."); ;
		}
	}
}
