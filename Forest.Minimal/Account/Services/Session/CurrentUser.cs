using System.Security.Claims;
using Forest.Minimal.Account.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Forest.Minimal.Account.Services.Session;

public sealed class CurrentUser : ICurrentUser
{
    public CurrentUser(IHttpContextAccessor accessor)
    {
        var principal = accessor.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true) return;

        IsAuthenticated = true;

        if (Guid.TryParse(principal.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id))
            UserId = (EntityId)id;

        if (Guid.TryParse(principal.FindFirstValue(JwtRegisteredClaimNames.Jti), out var jti))
            TokenId = jti;

        Email = principal.FindFirstValue(JwtRegisteredClaimNames.Email);
        UserName = principal.FindFirstValue(JwtRegisteredClaimNames.UniqueName);

        if (Enum.TryParse<Roles>(principal.FindFirstValue(ClaimTypes.Role), ignoreCase: true, out var parsedRole))
            Role = parsedRole;
    }

    public bool IsAuthenticated { get; private init; }
    public EntityId? UserId { get; private init; }
    public Guid? TokenId { get; private init; }
    public string? Email { get; private init; }
    public string? UserName { get; private init; }
    public Roles? Role { get; private init; }
}
