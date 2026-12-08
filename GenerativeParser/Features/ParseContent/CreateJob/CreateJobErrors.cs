using Common.Errors;

namespace API.Features.ParseContent.CreateJob
{
	public static class CreateJobErrors
	{
		public static Error SaveFailed(Guid jobId) =>new Error(
			"CreateJob.SaveFailed",
			$"Database error occurred while saving the job with Id: {jobId}.",
			ErrorType.Failure);
		public static Error UnsupportedContentType() => new Error(
			"CreateJob.UnsupportedContentType",
			$"Requested parse content type is not supported.",
			ErrorType.Validation);
		public static Error ContentTypeTooLong(int maxLength) =>
		new(
			"CreateJob.ContentTypeTooLong",
			$"Field 'contentType' cannot exceed {maxLength} characters.",
			ErrorType.Validation);
		public static Error ContentTooLarge(int maxLength) => new Error(
			"CreateJob.ContentTooLarge",
			$"Encoded content exceeds the maximum allowed length of {maxLength} characters.",
			ErrorType.Validation);
	}
}
