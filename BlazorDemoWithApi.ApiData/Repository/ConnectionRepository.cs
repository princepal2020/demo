using BlazorDemoWithApi.ApiData.RepositoryI;
using Microsoft.Extensions.Configuration;

namespace BlazorDemoWithApi.ApiData.Repository
{
    public class ConnectionRepository : IConnectionRepository
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionName;
        public ConnectionRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<string> GetConnectionIdAsync()
        {
            var _connectionName = _configuration.GetValue<string>("DatabaseSettings:ConnectionString")
                            ?? throw new ArgumentNullException("DatabaseSettings:ConnectionString");
            return await Task.FromResult(_connectionName);
        }

    }
}
