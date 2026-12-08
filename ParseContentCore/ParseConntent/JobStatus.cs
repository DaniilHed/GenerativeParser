using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ParseContentCore.ParseContent
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum JobStatus
	{
		Completed,
		Pending,
		Failed,
		Processing
	}
}
