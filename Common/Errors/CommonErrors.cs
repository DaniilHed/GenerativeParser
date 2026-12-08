using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Errors
{
	public static class CommonErrors
	{
		public static Error Unexpected(string? description) => new Error(
			"General.Unexpected",
			String.IsNullOrWhiteSpace(description) ? "Unexpected error occured." : description,
			ErrorType.Failure);
		
	}
}
