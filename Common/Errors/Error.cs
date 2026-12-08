using Common;

namespace Common.Errors
{
	public enum ErrorType
	{
		Failure = 0,
		Validation = 1,
		NotFound = 2,
		Conflict = 3
	}
	//Common error record to use it for expected errors
	public  record  Error (string Code, string? Description = null,ErrorType Type=ErrorType.Failure)
	{
		public static readonly Error None = new(string.Empty);
		public static readonly Error NullValue = new("Error.NullValue", "The specified result value is null.",ErrorType.Validation);
		public static implicit operator Result(Error error) => Result.Failure(error);
	}
}
