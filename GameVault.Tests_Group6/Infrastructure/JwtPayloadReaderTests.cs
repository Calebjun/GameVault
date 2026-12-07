// Author: Layan Khalaf
// Purpose: Unit tests for JwtPayloadReader (requirement 10): reads email + role from the JWT payload.

using System.Security.Claims;
using GameVault.Tests.Helpers;
using GameVault.WebClient.Infrastructure;

namespace GameVault.Tests.Infrastructure;

public class JwtPayloadReaderTests
{
    // token with "email" and "role" claims
    [Fact]
    public void Read_ShortClaimNames_ReturnsEmailAndRole()
    {
        var token = TestHelper.FakeJwt(new Dictionary<string, object> { ["email"] = "admin@gv.com", ["role"] = "Admin" });

        var (email, role) = JwtPayloadReader.Read(token);

        Assert.Equal("admin@gv.com", email);
        Assert.Equal("Admin", role);
    }

    // token with the long ClaimTypes.Role name still gives the role
    [Fact]
    public void Read_LongClaimTypesRole_ReturnsRole()
    {
        // ClaimTypes.Role = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
        var token = TestHelper.FakeJwt(new Dictionary<string, object> { ["email"] = "g@gv.com", [ClaimTypes.Role] = "Gamer" });

        var (_, role) = JwtPayloadReader.Read(token);

        Assert.Equal("Gamer", role);
    }

    // user with several roles -> show the first one
    [Fact]
    public void Read_SeveralRoles_ReturnsTheFirst()
    {
        var token = TestHelper.FakeJwt(new Dictionary<string, object> { ["role"] = new[] { "Admin", "Gamer" } });

        var (_, role) = JwtPayloadReader.Read(token);

        Assert.Equal("Admin", role);
    }

    // broken tokens never crash, they just give (null, null)
    [Theory]
    [InlineData("not-a-jwt")]
    [InlineData("aaa.%%%notbase64%%%.ccc")]
    [InlineData("")]
    public void Read_MalformedToken_ReturnsNulls(string token)
    {
        var (email, role) = JwtPayloadReader.Read(token);

        Assert.Null(email);
        Assert.Null(role);
    }
}
