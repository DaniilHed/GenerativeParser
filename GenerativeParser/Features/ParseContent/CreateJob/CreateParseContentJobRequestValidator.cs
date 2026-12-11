using System.Text.RegularExpressions;
using API.Features.ParseContent.CreateJob;
using API.Features.ParseContent.CreateJob.Contracts;
using API.Features.ParseContent.GetContentTypes;
using FluentValidation;

namespace GenerativeParser.Features.ParseContent.Validation
{
	public sealed partial class CreateParseContentJobRequestValidator : AbstractValidator<CreateParseContentJobRequest>
	{
		private const int MaxContentTypeLength = 64;
		private const int MaxBase64ContentLength = 10_000_000;

		[GeneratedRegex(@"^[a-zA-Z0-9][a-zA-Z0-9._-]*$")]
		private static partial Regex ContentTypeFormatRegex();

		public CreateParseContentJobRequestValidator(IContentTypesStore contentTypesStore)
		{
			var tooLongError = CreateJobErrors.ContentTypeTooLong(MaxContentTypeLength);
			var tooLargeError = CreateJobErrors.ContentTooLarge(MaxBase64ContentLength);
			var unsupportedTypeError = CreateJobErrors.UnsupportedContentType();

			RuleFor(x => x.ContentType)
				.NotEmpty()
					.WithMessage("Field 'contentType' cannot be empty.")
				.MaximumLength(MaxContentTypeLength)
					.WithErrorCode(tooLongError.Code)
					.WithMessage(tooLongError.Description!)
				.Must(contentType => contentTypesStore.IsEmpty || contentTypesStore.IsSupported(contentType))
					.WithErrorCode(unsupportedTypeError.Code)
					.WithMessage(unsupportedTypeError.Description!);

			RuleFor(x => x.Content)
				.NotEmpty()
					.WithMessage("Field 'content' cannot be empty.")
				.MaximumLength(MaxBase64ContentLength)
					.WithErrorCode(tooLargeError.Code)
					.WithMessage(tooLargeError.Description!);
		}
	}
}