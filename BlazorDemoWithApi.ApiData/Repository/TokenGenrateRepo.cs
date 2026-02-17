using BlazorDemoWithApi.ApiData.RepositoryI;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BlazorDemoWithApi.ApiData.Repository
{
    public class TokenGenrateRepo : ITokenGenrateRepo
    {
        private readonly IConfiguration _config;

        public TokenGenrateRepo(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateToken(int userId, string username, string role)
        {
            var key = Encoding.UTF8.GetBytes(_config["JwtSettings:Key"]);
            var issuer = _config["JwtSettings:Issuer"];
            var audience = _config["JwtSettings:Audience"];

            // Add claims
            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // unique ID
        };

            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1), // token valid for 1 hour
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        //private readonly string _secretKey;
        //private readonly int _expiryMinutes;

        //public TokenGenrateRepo(IConfiguration configuration)
        //{
        //    _secretKey = configuration.GetValue<string>("JwtSettings:SecretKey")
        //                 ?? throw new ArgumentNullException("JwtSettings:SecretKey");
        //    _expiryMinutes = configuration.GetValue<int>("JwtSettings:ExpiryMinutes");
        //}

        //public string CreateToken(string userId, string email)
        //{
        //    var tokenHandler = new JwtSecurityTokenHandler();
        //    var key = Encoding.ASCII.GetBytes(_secretKey);

        //    var tokenDescriptor = new SecurityTokenDescriptor
        //    {
        //        Subject = new ClaimsIdentity(new[]
        //        {
        //    new Claim("id", userId),
        //    new Claim(ClaimTypes.Email, email)
        //}),
        //        NotBefore = DateTime.UtcNow,
        //        Expires = DateTime.UtcNow.AddMinutes(_expiryMinutes), // must be AFTER NotBefore
        //        SigningCredentials = new SigningCredentials(
        //            new SymmetricSecurityKey(key),
        //            SecurityAlgorithms.HmacSha256Signature)
        //    };

        //    var token = tokenHandler.CreateToken(tokenDescriptor);
        //    return tokenHandler.WriteToken(token);
        //}

        //public ClaimsPrincipal? ValidateToken(string token)
        //{
        //    if (string.IsNullOrWhiteSpace(token))
        //        return null;

        //    var tokenHandler = new JwtSecurityTokenHandler();
        //    var key = Encoding.ASCII.GetBytes(_secretKey);

        //    try
        //    {
        //        var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
        //        {
        //            ValidateIssuerSigningKey = true,
        //            IssuerSigningKey = new SymmetricSecurityKey(key),
        //            ValidateIssuer = false,
        //            ValidateAudience = false,
        //            ClockSkew = TimeSpan.FromMinutes(5) // No extra time
        //        }, out SecurityToken validatedToken);

        //        return principal;
        //    }
        //    catch
        //    {
        //        return null; // token invalid or expired
        //    }
        //}
    }
}
