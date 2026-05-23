using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Security;

public class JwtSettings(IConfiguration configuration)
{
    private const string Section = "Jwt";

    public string Issuer => configuration.GetSection(Section)["Issuer"]
        ?? throw new InvalidOperationException("Jwt:Issuer is not set.");

    public string Audience => configuration.GetSection(Section)["Audience"]
        ?? throw new InvalidOperationException("Jwt:Audience is not set.");

    public string Secret => configuration.GetSection(Section)["SecretKey"]
        ?? throw new InvalidOperationException("Jwt:SecretKey is not set.");

    public int ExpirationInMinutes => configuration.GetSection(Section).GetValue<int>("ExpiryInMinutes");

    public int RefreshTokenDays => configuration.GetSection(Section).GetValue<int>("RefreshTokenDays");

    public SymmetricSecurityKey GetSymmetricKey() =>
        new(Encoding.UTF8.GetBytes(Secret));
}
