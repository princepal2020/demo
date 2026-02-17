namespace BlazorDemoWithApi.ApiData.RepositoryI
{
    public interface IConnectionRepository
    {
        public Task<string> GetConnectionIdAsync();
    }
}
