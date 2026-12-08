using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.DTOs
{
	public sealed record ContentTypesChanged(IReadOnlyList<string> Types);
}
