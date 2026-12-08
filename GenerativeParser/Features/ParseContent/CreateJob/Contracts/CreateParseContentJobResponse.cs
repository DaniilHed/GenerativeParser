using System;
using System.Collections.Generic;
using System.Text;

namespace API.Features.ParseContent.CreateJob.Contracts
{
	public sealed record CreateParseContentJobResponse(Guid JobId, string Status);
}
