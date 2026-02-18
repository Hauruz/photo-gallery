using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using PhotoGallery.Infrastructure.Services;
using Xunit;

namespace PhotoGallery.Tests;

public class TokenServiceTests
{
    private static TokenService CreateService()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "SuperSecretTestKeyThatIsAtLeast32CharsLong!!",
                ["Jwt:Issuer"] = "TestIssuer",
                ["Jwt:Audience"] = "TestAudience"
            })
            .Build();

        return new TokenService(config);
    }

    [Fact]
    public void CreateToken_ReturnsValidJwt()
    {
        var service = CreateService();

        var token = service.CreateToken("user-123", "test@example.com", new List<string> { "User" });

        Assert.NotNull(token);
        Assert.NotEmpty(token);

        var handler = new JwtSecurityTokenHandler();
        Assert.True(handler.CanReadToken(token));
    }

    [Fact]
    public void CreateToken_ContainsCorrectClaims()
    {
        var service = CreateService();

        var token = service.CreateToken("user-123", "test@example.com", new List<string> { "Admin" });

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        Assert.Equal("TestIssuer", jwt.Issuer);
        Assert.Contains("TestAudience", jwt.Audiences);

        var nameId = jwt.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value;
        Assert.Equal("user-123", nameId);

        var email = jwt.Claims.First(c => c.Type == ClaimTypes.Email).Value;
        Assert.Equal("test@example.com", email);

        var role = jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value;
        Assert.Equal("Admin", role);
    }

    [Fact]
    public void CreateToken_ExpiresIn12Hours()
    {
        var service = CreateService();

        var token = service.CreateToken("user-123", "test@example.com", new List<string> { "User" });

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        var expiry = jwt.ValidTo;
        var diff = expiry - DateTime.UtcNow;

        Assert.InRange(diff.TotalHours, 11.9, 12.1);
    }

    [Fact]
    public void CreateToken_MultipleRoles_AllIncluded()
    {
        var service = CreateService();

        var token = service.CreateToken("user-123", "test@example.com", new List<string> { "Admin", "User" });

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        var roles = jwt.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();

        Assert.Contains("Admin", roles);
        Assert.Contains("User", roles);
    }
}
