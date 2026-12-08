namespace ParseContentCore.ParseContent
{
	public sealed record ParsedItem
	(
		IReadOnlyDictionary<string,object?> Values
	);
}
