using System.Security.Claims;

namespace BlazorDemoWithApi.ApiData.RepositoryI
{
    public interface ITokenGenrateRepo
    {
        public string GenerateToken(int userId, string username, string role);
        //public ClaimsPrincipal? ValidateToken(string token);
    }
}
