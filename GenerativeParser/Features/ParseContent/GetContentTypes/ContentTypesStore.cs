namespace API.Features.ParseContent.GetContentTypes
{
	public sealed class ContentTypesStore : IContentTypesStore
	{
		private Snapshot _currentTypes= Snapshot.Empty;
		public bool IsEmpty => _currentTypes.List.Count==0;
		public int Count => _currentTypes.List.Count;

		public IReadOnlyList<string> GetAll()=>Volatile.Read(ref _currentTypes).List;

		public bool IsSupported(string types)
		{
			if (string.IsNullOrEmpty(types)) 
			{
				return false;
			}
			return Volatile.Read(ref _currentTypes).Set.Contains(types);
		}

		public void Update(IEnumerable<string> types)
		{
			ArgumentNullException.ThrowIfNull(types);

			var distinctList = types
				.Where(t=>!string.IsNullOrWhiteSpace(t))
				.Distinct(StringComparer.OrdinalIgnoreCase)
				.ToArray();
			var set = new HashSet<string>(distinctList, StringComparer.OrdinalIgnoreCase);
			Volatile.Write(ref _currentTypes, new Snapshot(distinctList, set));
		}

		private sealed record Snapshot( IReadOnlyList<string> List, HashSet<string> Set )
		{
			public static readonly Snapshot Empty = new Snapshot(
				Array.Empty<string>(), 
				new HashSet<string>(StringComparer.OrdinalIgnoreCase));
		}
	}
}
