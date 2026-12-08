using Common.Errors;
using ParseContentCore.ParseContent;

namespace API.Features.ParseContent.GetParsedContent
{
	public static class ParsedContentJobErrors
	{
		public static Error NotFound(Guid jobId) =>new(
			"Job.NotFound",
			$"Job with Id: {jobId} does not exist in the database.",
			ErrorType.NotFound);

		public static Error Failed(string? code, string? message) =>new Error(
				string.IsNullOrWhiteSpace(code) ? "Job.Failed" : code,
				string.IsNullOrWhiteSpace(message)? "Job failed due to an unspecified error.": message,
				ErrorType.Failure);

		public static Error NotCompleted(JobStatus status) =>new Error(
				"Job.NotCompleted",
				$"Current job status is {status}.",
				ErrorType.Conflict);

		public static Error ResultMissing(Guid jobId) =>new Error(
				"Job.ResultMissing",
				$"Completed job '{jobId}' has no parsed content.",
				ErrorType.NotFound);
	}
}
