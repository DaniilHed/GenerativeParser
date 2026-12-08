
using Common;

namespace WorkerService.Features.ParseContent.Interfaces
{
	public interface IBase64Decoder
	{
		Result<string> Decode(string content);
	}
}
