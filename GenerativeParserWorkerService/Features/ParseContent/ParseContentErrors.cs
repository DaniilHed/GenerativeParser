
using Common.Errors;

namespace GenerativeParserWorkerService.Features.ParseContent
{
	// List of expected errors for result pattern
	public static class ParseContentErrors
	{
		public static readonly Error EmptyContent = new(
			"Parse.EmptyContent",
			"Field 'content' cannot be empty.",
			ErrorType.Validation);

		public static readonly Error InvalidBase64 = new(
			"Parse.InvalidBase64",
			"Field 'content' is not a valid Base64 encoded string.",
			ErrorType.Validation);

		public static readonly Error UnsupportedType = new(
			"Parse.UnsupportedType",
			"The requested content type 'type' is missing or not supported.",
			ErrorType.Validation);

		// Parse errors for supported formats (INTERNAL_JSON / CSV)
		public static Error InvalidInternalJson(string details) => new(
			"Parse.InvalidInternalJson",
			$"Invalid internal JSON format: {details}",
			ErrorType.Validation);

		public static Error InvalidCsvFormat(string details) => new(
			"Parse.InvalidCsvFormat",
			$"Failed to parse CSV payload: {details}",
			ErrorType.Validation);

		// Common parse error
		public static Error ProcessingFailed(string details) => new(
			"Parse.ProcessingFailed",
			$"An error occurred while processing the payload: {details}",
			ErrorType.Failure);
	}
}
