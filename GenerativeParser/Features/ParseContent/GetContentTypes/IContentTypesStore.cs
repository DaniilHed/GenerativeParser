namespace API.Features.ParseContent.GetContentTypes
{
	public interface IContentTypesStore
	{
		IReadOnlyList<string> GetAll();
		bool IsSupported(string format);
		int Count {  get; }
		bool IsEmpty { get; }
		void Update(IEnumerable<string> formats);
	}
}
