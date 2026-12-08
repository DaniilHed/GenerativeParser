using Common;
using ParseContentCore.ParseContent;
using WorkerService.Features.ParseContent.Interfaces;

namespace WorkerService.Features.ParseContent
{
	public sealed class ParseContentPipeline(IBase64Decoder base64Decoder,IContentParserFactory processorFactory)
	{
		public Result<ParseContentResult> Execute (ParseContentJob job)
		{
			ArgumentNullException.ThrowIfNull(job);

			var decodedResult = base64Decoder.Decode(job.Content);
			if (decodedResult.IsFailure)
			{
				return decodedResult.Error;
			}

			var parserResult = processorFactory.GetParser(job.ContentType);
			if (parserResult.IsFailure)
			{
				return parserResult.Error;
			}

			var parsedResult = parserResult.Value.Parse(decodedResult.Value);
			if (parsedResult.IsFailure)
			{
				return parsedResult.Error;
			}

			return new ParseContentResult(parsedResult.Value.Count, parsedResult.Value);

		}
	}
}
